namespace Worker.Configuration
{
    public sealed record WorkerOptions
    {
        public string RedisHost { get; init; } = "redis";
        public int RedisPort { get; init; } = 6379;
        public int RedisDb { get; init; } = 0;
        public string? RedisPassword { get; init; }
        public string VoteQueue { get; init; } = "votes";

        public string PostgresHost { get; init; } = "db";
        public int PostgresPort { get; init; } = 5432;
        public string PostgresDatabase { get; init; } = "postgres";
        public string PostgresUser { get; init; } = "postgres";
        public string PostgresPassword { get; init; } = "postgres";

        public int PollIntervalMs { get; init; } = 100;
        public int KeepAliveIntervalMs { get; init; } = 10_000;

        public string PostgresConnectionString =>
            $"Host={PostgresHost};Port={PostgresPort};Database={PostgresDatabase};Username={PostgresUser};Password={PostgresPassword};"
                + "CommandTimeout=30;Timeout=30;";

        public string RedisConfiguration =>
            $"{RedisHost}:{RedisPort},defaultDatabase={RedisDb}" + (string.IsNullOrEmpty(RedisPassword) ? string.Empty : $",password={RedisPassword}");
    }
}
