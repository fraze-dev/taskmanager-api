using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Services;

namespace TaskManagerAPI
{
    public class DeleteTask
    {
        private readonly ILogger<DeleteTask> _logger;
        private readonly CosmosDbService _cosmosDbService;

        public DeleteTask(ILogger<DeleteTask> logger, CosmosDbService cosmosDbService)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
        }

        [Function("DeleteTask")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "tasks/{id}")] HttpRequest req,
             string id)
        {
            _logger.LogInformation($"Deleting task from Cosmos DB: {id}");

            try
            {
                await _cosmosDbService.DeleteTaskAsync(id);
                return new OkObjectResult($"Task {id} deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting task: {ex.Message}");
                return new NotFoundObjectResult($"Task {id} not found");
            }
        }
    }
}