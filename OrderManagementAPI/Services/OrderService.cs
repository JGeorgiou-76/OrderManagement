using log4net;
using Microsoft.Extensions.Options;
using OrderManagementAPI.Configuration;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Models;

namespace OrderManagementAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly ILog _logger;
        private readonly IDataStore _dataStore;
        private readonly IArticleService _articleService;
        private readonly VATSettings _vatSettings;
        private readonly object _lockObject = new object();

        public OrderService(IDataStore dataStore, IArticleService articleService, IOptions<VATSettings> vatSettings)
        {
            _logger = LogManager.GetLogger(typeof(OrderService));
            _dataStore = dataStore;
            _articleService = articleService;
            _vatSettings = vatSettings.Value;
        }

        public Order CreateOrder(Order order)
        {
            lock (_lockObject)
            {
                foreach (var item in order.OrderList)
                {
                    var article = _articleService.GetArticleById(item.ArticleId);
                    if (article == null)
                    {
                        _logger.Warn($"Article with ID: {item.ArticleId} not found for Order creation");
                        throw new InvalidOperationException($"Article with ID: {item.ArticleId} not found");
                    }
                    item.ArticleName = article.Name;
                    item.ArticleDescription = article.Description;
                    item.Price = article.Price;
                }
                order.Id = _dataStore.GetNextOrderId();
                order.OrderDate = DateTime.UtcNow;
                order.Status = OrderStatus.Pending;
                order.VATPercentage = _vatSettings.VATPercentage;

                _dataStore.Orders.Add(order.Id, order);
                _logger.Info($"Order created with ID: {order.Id}, Total Amount: R{order.TotalAmount:F2}");
                return order;
            }
        }

        public bool DeleteOrder(long Id)
        {
            lock (_lockObject)
            {
                if (_dataStore.Orders.Remove(Id))
                {
                    _logger.Info($"Order deleted with ID: {Id}");
                    return true;
                }
                _logger.Warn($"Order not found for deletion with ID: {Id}");
                return false;
            }
        }

        public IEnumerable<Order> GetAllOrders()
        {
            _logger.Info("Fetching all orders");
            lock (_lockObject)
            {
                return _dataStore.Orders.Values.ToList();
            }
        }

        public Order? GetOrderById(long Id)
        {
            _logger.Info($"Fetching order with ID: {Id}");
            lock (_lockObject)
            {
                if (_dataStore.Orders.TryGetValue(Id, out var order))
                {
                    return order;
                }
                else
                {
                    _logger.Warn($"Order with ID: {Id} not found");
                    return null;
                }
            }
        }

        public Order? UpdateOrder(long Id, Order order)
        {
            lock (_lockObject)
            {
                if (_dataStore.Orders.ContainsKey(Id))
                {
                    _dataStore.Orders[Id] = order;
                    _logger.Info($"Order updated with ID: {Id}");
                    return order;
                }
                else
                {
                    _logger.Warn($"Order with ID: {Id} not found, Update Order failed");
                    return null;
                }
            }
        }

        public Order? Checkout(long Id)
        {
            lock (_lockObject)
            {
                if (_dataStore.Orders.TryGetValue(Id, out var order))
                {
                    if (order.OrderList.Count == 0)
                    {
                        _logger.Warn($"Order with ID: {Id} has no items, Checkout failed");
                        throw new InvalidOperationException("Cannot checkout an order with no items.");
                    }

                    order.Status = OrderStatus.CheckedOut;
                    _logger.Info($"Order checked out with ID: {Id}, Total Amount: R{order.TotalAmount:F2}");
                    return order;
                }
                else
                {
                    _logger.Warn($"Order with ID: {Id} not found, Checkout failed");
                    return null;
                }
            }
        }
    }
}
