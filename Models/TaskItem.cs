using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace TaskManagerAPI.Models
{
    public class TaskItem
    {
        [JsonPropertyName("id")]
        [JsonProperty("id")]        
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("title")]
        [JsonProperty("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("isCompleted")]
        [JsonProperty("isCompleted")]
        public bool IsCompleted { get; set; } = false;

        [JsonPropertyName("createdAt")]
        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("dueDate")]
        [JsonProperty("dueDate")]
        public DateTime? DueDate { get; set; }
    }
}