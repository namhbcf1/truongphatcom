import test from "node:test";
import assert from "node:assert/strict";
import { DatabaseSync } from "node:sqlite";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { handle, prune, valid } from "./api.mjs";
import { PANEL_HTML } from "./panel.mjs";

const dir = path.dirname(fileURLToPath(import.meta.url));
const schemaSql = fs.readFileSync(path.join(dir, "schema.sql"), "utf8");

function makeDb() {
  const db = new DatabaseSync(":memory:");
  db.exec(schemaSql);
  return {
    raw: db,
    prepare(sql) {
      let bound = [];
      return {
        bind(...args) {
          bound = args;
          return this;
        },
        run() {
          db.prepare(sql).run(...bound);
          return { success: true };
        },
        all() {
          return { results: db.prepare(sql).all(...bound) };
        },
      };
    },
  };
}

test("truongphatcom worker: UI render, specsDetail ingest, overview, hardware, state & rate limit", async () => {
  const db = makeDb();
  const env = {
    DB: db,
    ADMIN_KEY: "0123456789abcdef0123456789abcdef",
    LIMIT: { limit: async () => ({ success: true }) },
  };
  const call = (p, body = null, admin = false) =>
    handle(
      new Request("https://truongphatcom-reports.bangachieu2.workers.dev" + p, {
        method: body ? "POST" : "GET",
        headers: {
          ...(body ? { "Content-Type": "application/json" } : {}),
          ...(admin ? { Authorization: "Bearer " + env.ADMIN_KEY } : {}),
        },
        body: body ? JSON.stringify(body) : undefined,
      }),
      env,
      PANEL_HTML
    );

  const htmlRes = await call("/");
  assert.equal(htmlRes.status, 200);
  const html = await htmlRes.text();
  assert.ok(html.includes("TRUONGPHATCOM"));
  assert.ok(!html.includes("TRUONGPHATDPI"));

  const now = Math.floor(Date.now() / 1000);
  const panicEvent = {
    id: "a".repeat(32),
    code: "panic",
    line: 1,
    version: "3.4.3",
    at: now,
    build: 26100,
    model: "MSI Katana 15",
    cpu: "Intel Core i7-13620H",
    gpu: "NVIDIA GeForce RTX 4060",
    ram: "16GB",
    board: "MS-1585",
    detail: "Dispatcher: IOException: No more data is available",
  };
  const hbEvent = {
    id: "b".repeat(32),
    code: "heartbeat",
    line: 0,
    version: "3.4.3",
    at: now,
    build: 26100,
    model: "MSI Katana 15",
    cpu: "Intel Core i7-13620H",
    gpu: "NVIDIA GeForce RTX 4060",
    ram: "16GB",
    board: "MS-1585",
  };

  assert.equal(valid(panicEvent, now), true);
  assert.equal(valid(hbEvent, now), true);
  assert.equal(valid({ ...panicEvent, code: "unknown_code" }, now), false);

  assert.equal((await call("/v1/events", panicEvent)).status, 204);
  assert.equal((await call("/v1/events", hbEvent)).status, 204);
  assert.equal((await call("/v1/events", { ...panicEvent, version: "bad" })).status, 400);

  const ovRes = await call("/api/overview?days=7");
  assert.equal(ovRes.status, 200);
  const ov = await ovRes.json();
  assert.equal(ov.rows.length, 1);
  assert.equal(ov.rows[0].code, "panic");
  assert.equal(ov.rows[0].detail, panicEvent.detail);
  assert.equal(ov.rows[0].state, "open");

  const hwRes = await call("/api/hardware?days=7");
  assert.equal(hwRes.status, 200);
  const hw = await hwRes.json();
  assert.equal(hw.rows.length, 1);
  assert.equal(hw.rows[0].heartbeats, 1);
  assert.equal(hw.rows[0].errors, 1);

  assert.equal((await call("/api/state", { code: "panic", line: 1, version: "3.4.3", state: "fixed" })).status, 401);
  assert.equal(
    (await call("/api/state", { code: "panic", line: 1, version: "3.4.3", state: "fixed" }, true)).status,
    204
  );
  db.raw.prepare("UPDATE issues SET changed = unixepoch() - 5").run();
  assert.equal((await call("/v1/events", { ...panicEvent, id: "c".repeat(32) })).status, 204);
  const ov2 = await (await call("/api/overview?days=7")).json();
  assert.equal(ov2.rows[0].state, "again");

  await prune(env);
  env.LIMIT.limit = async () => ({ success: false });
  assert.equal((await call("/v1/events", { ...panicEvent, id: "d".repeat(32) })).status, 429);
  db.raw.close();
});
