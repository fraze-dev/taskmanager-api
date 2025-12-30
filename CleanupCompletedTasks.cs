using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using TaskManagerAPI.Services;

namespace TaskManagerAPI
{
    public class CleanupCompletedTasks
    {
        private readonly ILogger<CleanupCompletedTasks> _logger;
        private readonly CosmosDbService _cosmosDbService;

        public CleanupCompletedTasks(ILogger<CleanupCompletedTasks> logger, CosmosDbService cosmosDbService)
        {
            _logger = logger;
            _cosmosDbService = cosmosDbService;
        }

        [Function("CleanupCompletedTasks")]
        public async Task Run([TimerTrigger("0 */1 * * * *")] TimerInfo myTimer)
        {
            _logger.LogInformation($"Cleanup function executed at {DateTime.UtcNow}");

            try
            {
                var allTasks = await _cosmosDbService.GetTasksAsync();

                var tasksToDelete = allTasks
                    .Where(t => t.IsCompleted && t.CreatedAt <DateTime.UtcNow.AddDays(-30))
                    .ToList();

                _logger.LogInformation($"Found {tasksToDelete.Count} tasks to clean up.");

                foreach (var task in tasksToDelete)
                {
                    await _cosmosDbService.DeleteTaskAsync(task.Id);
                    _logger.LogInformation($"Deleted old completed task: {task.Title}");
                }

                _logger.LogInformation($"Cleanup completed. Deleted {tasksToDelete.Count} tasks.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error during cleanup: {ex.Message}");
            }
        }
    }
}