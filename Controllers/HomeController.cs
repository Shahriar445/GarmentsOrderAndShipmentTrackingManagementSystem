using System.Diagnostics;
using System.Security.Claims;
using GarmentsOrderAndShipmentTrackingManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GarmentsOrderAndShipmentTrackingManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly GarmentsTrackingDbContext _context;

        public HomeController(GarmentsTrackingDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var buyerIdClaim = User.FindFirst("BuyerId")?.Value;
            int? buyerId = int.TryParse(buyerIdClaim, out var parsed) ? parsed : null;

            var ordersQuery = _context.Orders.AsQueryable();
            var shipmentsQuery = _context.Shipments.AsQueryable();

            if (role == "Buyer" && buyerId.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.BuyerId == buyerId.Value);
                shipmentsQuery = shipmentsQuery.Where(s => s.Order.BuyerId == buyerId.Value);
            }
            else
            {
                ViewBag.TotalBuyers = await _context.Buyers.CountAsync(b => b.IsActive);
                ViewBag.TotalProducts = await _context.Products.CountAsync(p => p.IsActive);
            }

            ViewBag.TotalOrders = await ordersQuery.CountAsync();
            ViewBag.PendingOrders = await ordersQuery.CountAsync(o => o.Status == "Pending");
            ViewBag.InProductionOrders = await ordersQuery.CountAsync(o => o.Status == "In Production");
            ViewBag.ReadyForShipmentOrders = await ordersQuery.CountAsync(o => o.Status == "Ready for Shipment");
            ViewBag.TotalShipments = await shipmentsQuery.CountAsync();
            ViewBag.DeliveredShipments = await shipmentsQuery.CountAsync(s => s.Status == "Delivered");

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
