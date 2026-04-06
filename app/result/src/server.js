import { createServer } from "node:http";
import { Server as SocketServer } from "socket.io";
import { Pool } from "pg";
import config from "./config.js";
import { createApp } from "./app.js";
import { VoteResultService } from "./services/voteResultService.js";

const pool = new Pool({
  connectionString: config.databaseUrl,
  max: 8,
  idleTimeoutMillis: 30000,
});
const voteService = new VoteResultService(pool);

const app = createApp({ voteService });
const httpServer = createServer(app);
const io = new SocketServer(httpServer, {
  cors: {
    origin: config.allowedOrigin,
    methods: ["GET", "POST"],
  },
});

let pollIntervalHandle;

const emitScores = async () => {
  try {
    const totals = await voteService.fetchTotals();
    io.emit("scores", JSON.stringify(totals));
  } catch (error) {
    console.error("failed to refresh scores", error);
  }
};

const startPolling = () => {
  clearInterval(pollIntervalHandle);
  pollIntervalHandle = setInterval(emitScores, config.pollIntervalMs);
};

const shutDown = async () => {
  clearInterval(pollIntervalHandle);
  await pool.end();
  httpServer.close(() => {
    process.exit(0);
  });
};

httpServer.listen(config.port, async () => {
  await voteService.ensureSchema();
  await emitScores();
  startPolling();
  console.log(`result service listening on ${config.port}`);
});

process.on("SIGTERM", shutDown);
process.on("SIGINT", shutDown);

export { app, httpServer, voteService, emitScores };
