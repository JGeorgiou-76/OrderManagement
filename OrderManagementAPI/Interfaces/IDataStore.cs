using OrderManagementAPI.Models;

namespace OrderManagementAPI.Interfaces
{
    public interface IDataStore
    {
        Dictionary<long, Article> Articles { get; }
        Dictionary<long, Order> Orders { get; }
        long GetNextArticleId();
        long GetNextOrderId();
    }
}
