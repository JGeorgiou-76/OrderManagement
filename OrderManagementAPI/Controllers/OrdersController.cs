using Microsoft.AspNetCore.Mvc;
using OrderManagementAPI.Interfaces;
using OrderManagementAPI.Models;

namespace OrderManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetAllOrders()
        {
            try
            {
                return Ok(_orderService.GetAllOrders());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all orders");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id:long}")]
        public ActionResult<Order> GetOrderById(long id)
        {
            try
            {
                var order = _orderService.GetOrderById(id);
                if (order == null)
                {
                    return NotFound($"Order with ID: {id} not found");
                }
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching order with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public ActionResult<Order> CreateOrder([FromBody] Order order)
        {
            try
            {
                if (order == null)
                {
                    return BadRequest("Order is Invalid");
                }
                var createdOrder = _orderService.CreateOrder(order);
                return CreatedAtAction(nameof(GetOrderById), new { id = createdOrder.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id:long}")]
        public ActionResult<Order> UpdateOrder(long id, [FromBody] Order order)
        {
            try
            {
                if (order == null)
                {
                    return BadRequest("Order is Invalid");
                }
                var updatedOrder = _orderService.UpdateOrder(id, order);
                if (updatedOrder == null)
                {
                    return NotFound($"Order with ID: {id} not found for update");
                }
                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating order with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id:long}")]
        public ActionResult DeleteOrder(long id)
        {
            try
            {
                var result = _orderService.DeleteOrder(id);
                if (!result)
                {
                    return NotFound($"Order with ID: {id} not found for deletion");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting order with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{id:long}/checkout")]
        public ActionResult<Order> Checkout(long id)
        {
            try
            {
                var checkedOutOrder = _orderService.Checkout(id);
                if (checkedOutOrder == null)
                {
                    return NotFound($"Order with ID: {id} not found for checkout");
                }
                return Ok(checkedOutOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error checking out order with ID: {id}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
