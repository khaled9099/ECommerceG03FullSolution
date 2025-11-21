using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ECommerceG03.Abstraction.Interfaces;

namespace ECommerceG03.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("user/{email}")]
        public async Task<IActionResult> GetAllOrdersForUser(string email)
        {
            var orders = await _orderService.GetAllOrdersForUserAsync(email);
            return Ok(orders);
        }

        [HttpGet("{id}/user/{email}")]
        public async Task<IActionResult> GetOrderById(int id, string email)
        {
            var order = await _orderService.GetOrderByIdAsync(id, email);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
