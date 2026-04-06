import express from "express";
import path from "node:path";
import { fileURLToPath } from "node:url";

const __dirname = path.dirname(fileURLToPath(import.meta.url));

export const createApp = ({ voteService, staticDir } = {}) => {
  if (!voteService) {
    throw new Error("voteService is required");
  }

  const app = express();
  app.use(express.urlencoded({ extended: false }));
  app.use(express.json());
  app.use(express.static(staticDir ?? path.join(__dirname, "..", "..", "public")));

  app.get("/api/health", (_req, res) => {
    res.json({ status: "ok" });
  });

  app.get("/api/scores", async (_req, res) => {
    try {
      const totals = await voteService.fetchTotals();
      res.json(totals);
    } catch (error) {
      res.status(502).json({ error: "failed to fetch scores" });
    }
  });

  app.get("/", (_req, res) => {
    res.sendFile(path.join(staticDir ?? path.join(__dirname, "..", "..", "public"), "index.html"));
  });

  return app;
};
