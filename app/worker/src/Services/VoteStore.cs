using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;

namespace Worker.Services
{
    public sealed class VoteStore
    {
        private readonly string _connectionString;

        public VoteStore(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task EnsureSchemaAsync(CancellationToken cancellationToken)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS votes (
                    id VARCHAR(255) PRIMARY KEY,
                    vote VARCHAR(255) NOT NULL
                )
            """;
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task UpsertVoteAsync(string voterId, string vote, CancellationToken cancellationToken)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO votes (id, vote)
                VALUES (@voterId, @vote)
                ON CONFLICT (id) DO UPDATE SET vote = EXCLUDED.vote
            """;
            command.Parameters.AddWithValue("@voterId", voterId);
            command.Parameters.AddWithValue("@vote", vote);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task<IReadOnlyDictionary<string, int>> GetTotalsAsync(CancellationToken cancellationToken)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT vote, COUNT(id)::INT AS count FROM votes GROUP BY vote";
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var totals = new Dictionary<string, int> { ["a"] = 0, ["b"] = 0 };
            while (await reader.ReadAsync(cancellationToken))
            {
                totals[reader.GetString(0)] = reader.GetInt32(1);
            }

            return totals;
        }
    }
}
