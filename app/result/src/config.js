import path from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = path.dirname(fileURLToPath(import.meta.url));

const PORT = Number(process.env.PORT || 4000);
const DATABASE_URL = process.env.DATABASE_URL || "postgres://postgres:postgres@db/postgres";
const POLL_INTERVAL_MS = Number(process.env.RESULT_POLL_INTERVAL_MS || 1000);
const ALLOWED_ORIGIN = process.env.ALLOWED_ORIGIN || "*";
const PUBLIC_DIR = process.env.RESULT_PUBLIC_DIR || path.join(__dirname, "..", "..", "public");

export default {
  port: PORT,
  databaseUrl: DATABASE_URL,
  pollIntervalMs: POLL_INTERVAL_MS,
  allowedOrigin: ALLOWED_ORIGIN,
  publicDir: PUBLIC_DIR,
};
