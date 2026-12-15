import { handle, prune } from "./api.mjs";
import { PANEL_HTML } from "./panel.mjs";

export default {
  fetch: (req, env) => handle(req, env, PANEL_HTML),
  scheduled: (_, env, ctx) => ctx.waitUntil(prune(env)),
};
