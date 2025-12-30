using Microsoft.Azure.Cosmos;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services
{
    public class CosmosDbService
    {
        private readonly Container _container;

        public CosmosDbService(string connectionString, string databaseName, string containerName)
        {
            var client = new CosmosClient(connectionString);
            _container = client.GetContainer(databaseName, containerName);
        }

        public async Task<List<TaskItem>> GetTasksAsync()
        {
            var query = _container.GetItemQueryIterator<TaskItem>();
            var results = new List<TaskItem>();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response);
            }
            return results;
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            var response = await _container.CreateItemAsync(task, new PartitionKey(task.Id));
            return response.Resource;
        }

        public async Task DeleteTaskAsync(string id)
        {
            await _container.DeleteItemAsync<TaskItem>(id, new PartitionKey(id));
        }

        public async Task<TaskItem?> GetTaskAsync(string id)
        {
            try
            {
                var response = await _container.ReadItemAsync<TaskItem>(id, new PartitionKey(id));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }
    }
}