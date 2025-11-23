using System.Text.Json;

namespace OrderManagementClient.Models
{
    public class TestAction
    {
        public string Type { get; set; } = string.Empty;
        public long? Id { get; set; }
        public JsonElement Data { get; set; }
    }
}