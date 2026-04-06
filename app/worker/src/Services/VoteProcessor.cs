using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Worker.Configuration;
using Worker.Models;

namespace Worker.Services
{
    public sealed class VoteProcessor : BackgroundService
    {
        private readonly ILogger<VoteProcessor> _logger;
        private readonly WorkerOptions _options;
        private readonly IConnectionMultiplexer _redis;
        private readonly VoteStore _voteStore;

        public VoteProcessor(
            ILogger<VoteProcessor> logger,
            WorkerOptions options,
            IConnectionMultiplexer redis,
            VoteStore voteStore)
        {
            _logger = logger;
            _options = options;
            _redis = redis;
            _voteStore = voteStore;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker starting up, queue={Queue}", _options.VoteQueue);
            await _voteStore.EnsureSchemaAsync(stoppingToken);

            var redisDb = _redis.GetDatabase(_options.RedisDb);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var entry = await redisDb.ListLeftPopAsync(_options.VoteQueue);
                    if (!entry.HasValue)
                    {
                        await Task.Delay(_options.PollIntervalMs, stoppingToken);
                        continue;
                    }

                    var vote = JsonSerializer.Deserialize<VoteMessage>(entry);
                    if (vote == null)
                    {
                        _logger.LogWarning("Malformed vote payload: {Payload}", entry);
                        continue;
                    }

                    await _voteStore.UpsertVoteAsync(vote.VoterId, vote.Vote, stoppingToken);
                    _logger.LogDebug("Stored vote entry {Vote} {VoterId}", vote.Vote, vote.VoterId);
                }
                catch (RedisConnectionException redisEx)
                {
                    _logger.LogWarning(redisEx, "Redis connection issue, retrying");
                    await Task.Delay(_options.KeepAliveIntervalMs, stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogWarning(ex, "Worker loop error, sleeping");
                    await Task.Delay(_options.PollIntervalMs, stoppingToken);
                }
            }

            _logger.LogInformation("Worker stopping gracefully");
        }
    }
}
