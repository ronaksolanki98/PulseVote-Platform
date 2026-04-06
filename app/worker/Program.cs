using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using Worker.Configuration;
using Worker.Services;

namespace Worker
{
    public static class Program
    {
        public static async Task<int> Main(string[] args)
        {
            using var host = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((context, builder) =>
                {
                    builder.AddEnvironmentVariables(prefix: "WORKER_");
                })
                .ConfigureServices((context, services) =>
                {
                    var options = context.Configuration.Get<WorkerOptions>() ?? new WorkerOptions();
                    services.AddSingleton(options);
                    services.AddSingleton(sp =>
                    {
                        var config = ConfigurationOptions.Parse(options.RedisConfiguration);
                        config.AbortOnConnectFail = false;
                        config.ReconnectRetryPolicy = new ExponentialRetry(1000);
                        config.ConnectRetry = 5;
                        config.ConnectTimeout = 5000;
                        return ConnectionMultiplexer.Connect(config);
                    });
                    services.AddSingleton(sp => new VoteStore(options.PostgresConnectionString));
                    services.AddHostedService<VoteProcessor>();
                })
                .ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddSimpleConsole(options =>
                    {
                        options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
                    });
                })
                .Build();

            await host.RunAsync();
            return 0;
        }
    }
}
