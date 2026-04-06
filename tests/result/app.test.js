import test from "node:test";
import assert from "node:assert/strict";
import http from "node:http";
import { fileURLToPath } from "node:url";
import path from "node:path";

import { createApp } from "../../app/result/src/app.js";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const publicDir = path.join(__dirname, "../../app/result/public");

test("health route returns ok", async (t) => {
  const app = createApp({
    voteService: { fetchTotals: async () => ({ a: 1, b: 2 }) },
    staticDir: publicDir,
  });
  const server = http.createServer(app);
  server.listen(0);
  await t.test("responds with status", async () => {
    const { port } = server.address();
    const response = await fetch(`http://127.0.0.1:${port}/api/health`);
    assert.strictEqual(response.status, 200);
    const payload = await response.json();
    assert.strictEqual(payload.status, "ok");
  });
  server.close();
});

test("scores route forwards voteService values", async () => {
  const stub = {
    fetchTotals: async () => ({ a: 3, b: 5 }),
  };
  const app = createApp({ voteService: stub, staticDir: publicDir });
  const server = http.createServer(app);
  server.listen(0);
  const { port } = server.address();
  const response = await fetch(`http://127.0.0.1:${port}/api/scores`);
  const payload = await response.json();
  assert.deepStrictEqual(payload, { a: 3, b: 5 });
  server.close();
});
