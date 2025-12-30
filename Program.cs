using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TaskManagerAPI.Services;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        var connectionString = Environment.GetEnvironmentVariable("CosmosDBConnection");
        services.AddSingleton(new CosmosDbService(
            connectionString ?? throw new InvalidOperationException("CosmosDBConnection not found"),
            "TaskManagerDB",
            "Tasks"
        ));

    })
    .Build();

host.Run();