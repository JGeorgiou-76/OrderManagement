namespace OrderManagementClient.Models
{
    public class TestConfiguration
    {
        public string BaseUrl { get; set; } = string.Empty;
        public List<TestScenario> TestScenario { get; set; } = new();
    }
}
