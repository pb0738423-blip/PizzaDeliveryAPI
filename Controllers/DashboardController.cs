using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaDeliveryAPI.Data;

namespace PizzaDeliveryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            // 1. Total Products - Pizzas table se
            var totalProducts = await _context.Pizzas.CountAsync();

            // 2. Total Orders - Orders table se
            var totalOrders = await _context.Orders.CountAsync();

            // 3. Total Revenue - Order.Total ka sum
            var totalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.Total) ?? 0;

            // 4. Low Stock Alert - Stock 5 se kam wali Pizza
            var lowStockItems = await _context.Pizzas
                .Where(p => p.Stock < 5)
                .Select(p => new { p.Name, p.Stock, p.Price })
                .ToListAsync();

            return Ok(new
            {
                totalProducts = totalProducts,
                totalOrders = totalOrders,
                totalRevenue = totalRevenue,
                lowStockCount = lowStockItems.Count,
                lowStockItems = lowStockItems
            });
        }
    }
}