CREATE TABLE IF NOT EXISTS events (
  id TEXT PRIMARY KEY,
  code TEXT NOT NULL,
  version TEXT NOT NULL,
  build INTEGER NOT NULL DEFAULT 0,
  model TEXT NOT NULL DEFAULT '',
  cpu TEXT NOT NULL DEFAULT '',
  gpu TEXT NOT NULL DEFAULT '',
  ram TEXT NOT NULL DEFAULT '',
  board TEXT NOT NULL DEFAULT '',
  ssd TEXT NOT NULL DEFAULT '',
  ec_fw TEXT NOT NULL DEFAULT '',
  fan_mode TEXT NOT NULL DEFAULT '',
  cpu_temp INTEGER NOT NULL DEFAULT -1,
  gpu_temp INTEGER NOT NULL DEFAULT -1,
  fan_rpm INTEGER NOT NULL DEFAULT -1,
  detail TEXT NOT NULL DEFAULT '',
  at INTEGER NOT NULL,
  line INTEGER NOT NULL,
  received INTEGER DEFAULT (unixepoch())
);

CREATE INDEX IF NOT EXISTS by_time ON events(at);
CREATE INDEX IF NOT EXISTS idx_events_grp ON events(code, line, version, at DESC);

CREATE TABLE IF NOT EXISTS issues (
  code TEXT NOT NULL,
  line INTEGER NOT NULL,
  version TEXT NOT NULL,
  state TEXT NOT NULL,
  changed INTEGER DEFAULT (unixepoch()),
  PRIMARY KEY (code, line, version)
);
