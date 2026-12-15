const codes = new Set(
  "panic startup heartbeat test admin registry service network power gpu audio ui update_check".split(" ")
);
const states = new Set(["open", "working", "fixed"]);
const headers = {
  "Cache-Control": "no-store",
  "X-Content-Type-Options": "nosniff",
  "Referrer-Policy": "no-referrer",
  "Content-Security-Policy":
    "default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'",
};

function reply(status, data = null) {
  return new Response(data, { status, headers });
}

function group(e) {
  return (
    e &&
    codes.has(e.code) &&
    Number.isInteger(e.line) &&
    e.line >= 0 &&
    e.line <= 10000000 &&
    (e.code === "panic" || e.line === 0) &&
    typeof e.version === "string" &&
    /^\d{1,4}\.\d{1,4}\.\d{1,4}$/.test(e.version)
  );
}

const specOk = (v, max = 64) =>
  typeof v === "string" &&
  v.length >= 1 &&
  v.length <= max &&
  /^[a-zA-Z0-9 ._()+/-]+$/.test(v) &&
  !/\d{8}/.test(v);

const optText = (v, max = 32) =>
  typeof v === "string" &&
  v.length <= max &&
  /^[a-zA-Z0-9 ._()+/-]*$/.test(v) &&
  !/\d{8}/.test(v);

const optDetail = (v, max = 240) =>
  typeof v === "string" &&
  v.length <= max &&
  !/[\x00-\x08\x0b\x0c\x0e-\x1f]/.test(v);

const optInt = (v, min, max) => Number.isInteger(v) && v >= min && v <= max;

export function valid(e, now) {
  if (!group(e)) return false;
  const keys = Object.keys(e).sort().join();
  const legacy = keys === "at,build,code,id,line,model,version";
  const specs = keys === "at,board,build,code,cpu,gpu,id,line,model,ram,version";
  const specsDetail = keys === "at,board,build,code,cpu,detail,gpu,id,line,model,ram,version";
  const telem = keys === "at,board,build,code,cpu,cpu_temp,ec_fw,fan_mode,fan_rpm,gpu,gpu_temp,id,line,model,ram,version";
  const telemSsd = keys === "at,board,build,code,cpu,cpu_temp,ec_fw,fan_mode,fan_rpm,gpu,gpu_temp,id,line,model,ram,ssd,version";
  const telemDetail = keys === "at,board,build,code,cpu,cpu_temp,detail,ec_fw,fan_mode,fan_rpm,gpu,gpu_temp,id,line,model,ram,ssd,version";
  if (!legacy && !specs && !specsDetail && !telem && !telemSsd && !telemDetail) return false;
  if (
    !(
      typeof e.id === "string" &&
      /^[a-f0-9]{32}$/.test(e.id) &&
      Number.isInteger(e.at) &&
      e.at >= now - 604860 &&
      e.at <= now + 300 &&
      Number.isInteger(e.build) &&
      e.build >= 0 &&
      e.build < 1000000 &&
      typeof e.model === "string" &&
      /^[a-zA-Z0-9 ._()-]{1,48}$/.test(e.model) &&
      !/\d{8}/.test(e.model)
    )
  ) {
    return false;
  }
  if (legacy) return true;
  if (!(specOk(e.cpu, 64) && specOk(e.gpu, 64) && specOk(e.ram, 24) && specOk(e.board, 64))) {
    return false;
  }
  if ((specsDetail || telemDetail) && !optDetail(e.detail, 240)) return false;
  if (specs || specsDetail) return true;
  if ((telemSsd || telemDetail) && !optText(e.ssd, 64)) return false;
  return (
    optText(e.ec_fw, 24) &&
    optText(e.fan_mode, 24) &&
    optInt(e.cpu_temp, -1, 160) &&
    optInt(e.gpu_temp, -1, 160) &&
    optInt(e.fan_rpm, -1, 20000)
  );
}

async function read(req) {
  if (!req.headers.get("content-type")?.startsWith("application/json") || !req.body) return null;
  const reader = req.body.getReader();
  const decoder = new TextDecoder();
  let n = 0;
  let s = "";
  while (true) {
    const { done, value } = await reader.read();
    if (done) break;
    if ((n += value.length) > 2048) {
      await reader.cancel();
      return null;
    }
    s += decoder.decode(value, { stream: true });
  }
  try {
    return JSON.parse(s + decoder.decode());
  } catch {
    return null;
  }
}

async function authorized(req, key) {
  if (!key || key.length < 32) return false;
  const hash = async (s) =>
    new Uint8Array(await crypto.subtle.digest("SHA-256", new TextEncoder().encode(s)));
  const a = await hash(req.headers.get("Authorization") || "");
  const b = await hash("Bearer " + key);
  let diff = 0;
  for (let i = 0; i < a.length; i++) diff |= a[i] ^ b[i];
  return diff === 0;
}

export async function prune(env) {
  await env.DB.prepare("DELETE FROM events WHERE at < unixepoch() - 2592000").run();
}

export async function handle(req, env, page) {
  const url = new URL(req.url);
  const path = url.pathname;
  if (req.method === "GET" && path === "/") {
    return new Response(page, {
      headers: { ...headers, "Content-Type": "text/html; charset=utf-8" },
    });
  }

  const ingest = path === "/v1/events" && req.method === "POST";
  const overview = path === "/api/overview" && req.method === "GET";
  const hardware = path === "/api/hardware" && req.method === "GET";
  const summary = path === "/api/summary" && req.method === "GET";
  const setState = path === "/api/state" && req.method === "POST";
  if (!overview && !ingest && !hardware && !summary && !setState) {
    return reply(404);
  }

  if (env.LIMIT) {
    const ip = req.headers.get("CF-Connecting-IP") || "local";
    const key = (ingest ? "report:" : overview || hardware ? "read:" : "admin:") + ip;
    if (!(await env.LIMIT.limit({ key })).success) return reply(429);
  }

  if ((summary || setState) && !(await authorized(req, env.ADMIN_KEY))) {
    return reply(401);
  }

  const db = env.DB;
  if (ingest) {
    const e = await read(req);
    if (!valid(e, Math.floor(Date.now() / 1000))) return reply(400);
    await db
      .prepare(
        "INSERT OR IGNORE INTO events(id,code,version,build,model,cpu,gpu,ram,board,ssd,ec_fw,fan_mode,cpu_temp,gpu_temp,fan_rpm,detail,at,line) VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)"
      )
      .bind(
        e.id,
        e.code,
        e.version,
        e.build,
        e.model,
        e.cpu || "",
        e.gpu || "",
        e.ram || "",
        e.board || "",
        e.ssd || "",
        e.ec_fw || "",
        e.fan_mode || "",
        Number.isInteger(e.cpu_temp) ? e.cpu_temp : -1,
        Number.isInteger(e.gpu_temp) ? e.gpu_temp : -1,
        Number.isInteger(e.fan_rpm) ? e.fan_rpm : -1,
        e.detail || "",
        e.at,
        e.line
      )
      .run();
    return reply(204);
  }

  if (setState) {
    const e = await read(req);
    if (!group(e) || !states.has(e.state)) return reply(400);
    await db
      .prepare(
        "INSERT OR REPLACE INTO issues(code,line,version,state,changed) VALUES(?,?,?,?,unixepoch())"
      )
      .bind(e.code, e.line, e.version, e.state)
      .run();
    return reply(204);
  }

  const days = Number(url.searchParams.get("days") || 7);
  if (![1, 7, 30].includes(days)) return reply(400);

  if (hardware) {
    const { results } = await db
      .prepare(
        `SELECT model, board, cpu, gpu, ram,
          max(build) latest_build,
          group_concat(DISTINCT version) versions,
          count(*) n,
          sum(CASE WHEN code='heartbeat' THEN 1 ELSE 0 END) heartbeats,
          sum(CASE WHEN code!='heartbeat' THEN 1 ELSE 0 END) errors,
          min(at) first,
          max(at) last
         FROM events
         WHERE at >= unixepoch() - ? AND model != ''
         GROUP BY model, board, cpu, gpu, ram
         ORDER BY n DESC, last DESC
         LIMIT 1000`
      )
      .bind(days * 86400)
      .all();
    return Response.json({ rows: results || [] }, { headers });
  }

  const whereClause = overview
    ? "WHERE e.at >= unixepoch() - ? AND e.code != 'heartbeat'"
    : "WHERE e.at >= unixepoch() - ?";
  const { results } = await db
    .prepare(
      `SELECT e.code, e.line, e.version, e.build, e.model, e.cpu, e.gpu, e.ram, e.board, e.detail,
        date(e.at, 'unixepoch', '+7 hours') day,
        count(*) n,
        min(e.at) first,
        max(e.at) last,
        CASE
          WHEN i.state = 'fixed' AND max(e.received) > i.changed THEN 'again'
          ELSE coalesce(i.state, 'open')
        END state
       FROM events e
       LEFT JOIN issues i USING(code, line, version)
       ${whereClause}
       GROUP BY e.code, e.line, e.version, e.build, e.model, e.cpu, e.gpu, e.ram, e.board, e.detail, day
       ORDER BY last DESC
       LIMIT 5001`
    )
    .bind(days * 86400)
    .all();

  const rows = results || [];
  return Response.json({ rows: rows.slice(0, 5000), truncated: rows.length > 5000 }, { headers });
}
