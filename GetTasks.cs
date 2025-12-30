using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Services;

namespace TaskManagerAPI
{
    public class GetTasks
    {
        private readonly ILogger<GetTasks> _logger;
        private readonly CosmosDbService _cosmosDbService;

        public GetTasks(ILogger<GetTasks> logger, CosmosDbService cosmosDbService)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
        }

        [Function("GetTasks")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            _logger.LogInformation(" Getting all tasks from Cosmos DB. C# HTTP trigger function processed a request.");

            try
            {
                var tasks = await _cosmosDbService.GetTasksAsync();
                return new OkObjectResult(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting tasks: {ex.Message}");
                return new StatusCodeResult(500);
            }
        }
    }
}

