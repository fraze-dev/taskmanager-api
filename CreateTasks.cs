using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

namespace TaskManagerAPI
{
    public class CreateTask
    {
        private readonly ILogger<CreateTask> _logger;
        private readonly CosmosDbService _cosmosDbService;

        public CreateTask(ILogger<CreateTask> logger, CosmosDbService cosmosDbService)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
        }

        [Function("CreateTask")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
        {
            _logger.LogInformation("Creating a new task in Cosmos DB");

            try
            {
                string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
                var task = JsonSerializer.Deserialize<TaskItem>(requestBody, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });

                if (task == null || string.IsNullOrEmpty(task.Title))
                {
                    return new BadRequestObjectResult("Task title is required");
                }

                /*
                if (string.IsNullOrEmpty(task.Id))
                {
                    task.Id = Guid.NewGuid().ToString();
                }

                
                if (task.CreatedAt == default)
                {
                    task.CreatedAt = DateTime.UtcNow;
                }

                _logger.LogInformation($"Task object before cosmos: Id={task.Id}. Title={task.Title}");
                */

                var createdTask = await _cosmosDbService.CreateTaskAsync(task);
                _logger.LogInformation($"Task created: {createdTask.Title}");
                
                return new OkObjectResult(createdTask);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating task: {ex.Message}");
                return new BadRequestObjectResult($"Error: {ex.Message}");
            }
        }
    }
}