namespace OrderManagementAPI.Models
{
    public class OrderItem
    {
        public long ArticleId { get; set; }
        public string ArticleName { get; set; } = string.Empty;
        public string ArticleDescription { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalCost => Price * Quantity;
    }
}