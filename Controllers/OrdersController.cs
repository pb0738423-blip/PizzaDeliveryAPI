using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaDeliveryAPI.Data;
using PizzaDeliveryAPI.Models;
using PizzaDeliveryAPI.Services;

namespace PizzaDeliveryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly DiscountService _discountService;

        public OrdersController(AppDbContext context, DiscountService discountService)
        {
            _context = context;
            _discountService = discountService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderRequest request)
        {
            decimal subTotal = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in request.Items)
            {
                var pizza = await _context.Pizzas.FindAsync(item.PizzaId);
                if (pizza == null) return BadRequest($"Pizza Id {item.PizzaId} nahi mili");

                subTotal += pizza.Price * item.Quantity;
                orderItems.Add(new OrderItem
                {
                    PizzaId = item.PizzaId,
                    Quantity = item.Quantity,
                    Price = pizza.Price
                });
            }

            decimal discount = _discountService.GetDiscount(subTotal);
            decimal total = subTotal - discount;

            var order = new Order
            {
                CustomerName = request.CustomerName,
                Phone = request.Phone,
                Address = request.Address,
                SubTotal = subTotal,
                Discount = discount,
                Total = total,
                CreatedAt = DateTime.Now,
                Items = orderItems
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { order.Id, order.SubTotal, order.Discount, order.Total, Message = "Order Placed!" });
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Orders.Include(o => o.Items).ToListAsync();
            return Ok(orders);
        }
    }

    public class OrderRequest
    {
        public string CustomerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public int PizzaId { get; set; }
        public int Quantity { get; set; }
    }
}