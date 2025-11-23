namespace OrderManagementClient.Models
{
    public class TestScenario
    {
        public string Name { get; set; } = string.Empty;
        public List<TestAction> Actions { get; set; } = new();
    }
}