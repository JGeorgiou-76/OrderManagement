namespace OrderManagementAPI.Models
{
    public class Order
    {
        public long Id { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> OrderList { get; set; } = new List<OrderItem>();
        public OrderStatus Status { get; set; }
        public decimal SubTotal => OrderList.Sum(x => x.TotalCost);
        public decimal VATPercentage { get; set; }
        public decimal VATAmount => Math.Round(SubTotal * (VATPercentage / 100), 2);
        public decimal TotalAmount => SubTotal + VATAmount;

    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        CheckedOut,
        Shipped,
        Delivered,
        Cancelled
    }
}
