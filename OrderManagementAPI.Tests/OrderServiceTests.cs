using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using OrderManagementAPI.Configuration;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Models;
using OrderManagementAPI.Services;

namespace OrderManagementAPI.Tests
{
    public class OrderServiceTests
    {
        private readonly IDataStore _dataStore;
        private readonly IOrderService _orderService;
        private readonly IArticleService _articleService;
        private readonly IOptions<VATSettings> _vatSettings;

        public OrderServiceTests()
        {
            _dataStore = new DataStore(Mock.Of<ILogger<DataStore>>());
            _articleService = new ArticleService(_dataStore);
            _vatSettings = Options.Create(new VATSettings { VATPercentage = 15 });
            _orderService = new OrderService(_dataStore, _articleService, _vatSettings);
        }

        [Fact]
        public void CreateOrder_ShouldAddNewOrder()
        {
            // Arrange
            var newOrder = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 1, Quantity = 2 },
                    new OrderItem { ArticleId = 2, Quantity = 1 }
                }
            };

            // Act
            var createdOrder = _orderService.CreateOrder(newOrder);

            // Assert
            createdOrder.Id.Should().BeGreaterThan(0);
            createdOrder.OrderList.Should().HaveCount(2);
            createdOrder.TotalAmount.Should().BeGreaterThan(0);
            createdOrder.VATPercentage.Should().Be(15);
        }

        [Fact]
        public void Create_ShouldFailWithInvalidArticleId()
        {
            // Arrange
            var newOrder = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 999, Quantity = 2 }
                }
            };

            // Act
            var act = () => _orderService.CreateOrder(newOrder);

            // Assert
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Article with ID: 999 not found");
        }

        [Fact]
        public void GetAllOrders_ShouldReturnAllOrders()
        {
            // Arrange
            var order1 = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 1, Quantity = 1 }
                }
            };
            var order2 = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 2, Quantity = 3 }
                }
            };
            _orderService.CreateOrder(order1);
            _orderService.CreateOrder(order2);

            // Act
            var orders = _orderService.GetAllOrders().ToList();

            // Assert
            orders.Should().NotBeNull();
            orders.Should().HaveCount(2);
        }

        [Fact]
        public void GetOrderById_ShouldReturnCorrectOrder()
        {
            // Arrange
            var order1 = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 1, Quantity = 1 }
                }
            };
            var order2 = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 2, Quantity = 3 }
                }
            };
            _orderService.CreateOrder(order1);
            _orderService.CreateOrder(order2);

            // Act
            var fetchedOrder = _orderService.GetOrderById(2);

            // Assert
            fetchedOrder.Should().NotBeNull();
            fetchedOrder!.OrderList[0].Quantity.Should().Be(3);
        }

        [Fact]
        public void GetOrderById_ShouldReturnNullForNonExistentOrder()
        {
            // Act
            var fetchedOrder = _orderService.GetOrderById(999);
            // Assert
            fetchedOrder.Should().BeNull();
        }

        [Fact]
        public void Checkout_ShouldChangeStatusToCheckedOut()
        {
            // Arrange
            var newOrder = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 1, Quantity = 2 }
                }
            };

            // Act
            var createdOrder = _orderService.CreateOrder(newOrder);
            var checkedOutOrder = _orderService.Checkout(createdOrder.Id);

            // Assert
            checkedOutOrder.Should().NotBeNull();
            checkedOutOrder!.Status.Should().Be(OrderStatus.CheckedOut);
        }

        [Fact]
        public void Checkout_ShouldFailForEmptyOrder()
        {
            // Arrange
            var newOrder = new Order
            {
                OrderList = new List<OrderItem>()
            };

            // Act
            var createdOrder = _orderService.CreateOrder(newOrder);
            var act = () => _orderService.Checkout(createdOrder.Id);

            // Assert
            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Cannot checkout an order with no items.");
        }

        [Fact]
        public void DeleteOrder_ShouldRemoveOrder()
        {
            // Arrange
            var newOrder = new Order
            {
                OrderList = new List<OrderItem>
                {
                    new OrderItem { ArticleId = 1, Quantity = 2 }
                }
            };
            var createdOrder = _orderService.CreateOrder(newOrder);

            // Act
            var result = _orderService.DeleteOrder(createdOrder.Id);
            var orders = _orderService.GetAllOrders().ToList();

            // Assert
            result.Should().BeTrue();
            orders.Should().BeEmpty();
        }

        [Fact]
        public void DeleteOrder_ShouldReturnFalseForNonExistentOrder()
        {
            // Act
            var result = _orderService.DeleteOrder(999);
            // Assert
            result.Should().BeFalse();
        }
    }
}
