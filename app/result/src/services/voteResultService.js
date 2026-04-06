export class VoteResultService {
  constructor(pool) {
    this.pool = pool;
  }

  async ensureSchema() {
    const client = await this.pool.connect();
    try {
      await client.query(
        `CREATE TABLE IF NOT EXISTS votes (
          id VARCHAR(255) PRIMARY KEY,
          vote VARCHAR(255) NOT NULL
        )`
      );
    } finally {
      client.release();
    }
  }

  async fetchTotals() {
    const client = await this.pool.connect();
    try {
      const { rows } = await client.query(
        `SELECT vote, COUNT(id)::INT AS count FROM votes GROUP BY vote`
      );
      const totals = rows.reduce(
        (acc, row) => ({ ...acc, [row.vote]: row.count }),
        { a: 0, b: 0 }
      );
      return totals;
    } finally {
      client.release();
    }
  }
}
