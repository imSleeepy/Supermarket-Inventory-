using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SuperMarketInventory.Data;

namespace SuperMarketInventory.Controllers
{
    [Authorize(Roles = "Admin,Analyst")]
    public class AnalyticsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Index()
        {

            var categoryData = _context.Stocks
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    name = g.Key,
                    count = g.Count()
                })
                .ToList();

            var statusData = _context.Stocks
                .GroupBy(x => x.Status)
                .Select(g => new
                {
                    name = g.Key,
                    count = g.Count()
                })
                .ToList();

            var handlerData = _context.Stocks
                .GroupBy(x => x.Handler)
                .Select(g => new
                {
                    name = g.Key,
                    count = g.Count()
                })
                .ToList();

            var factoryData = _context.Stocks
                .GroupBy(x => x.Factory)
                .Select(g => new
                {
                    name = g.Key,
                    count = g.Count()
                })
                .ToList();

            ViewBag.CategoryData = categoryData;
            ViewBag.StatusData = statusData;
            ViewBag.HandlerData = handlerData;
            ViewBag.FactoryData = factoryData;

            ViewBag.TotalProducts = _context.Stocks.Count();

            ViewBag.ActiveCount = _context.Stocks
                .Count(x => x.Status == "On Stock");

            ViewBag.ExpiredCount = _context.Stocks
                .Count(x => x.Status == "Expired");

            ViewBag.LowStockCount = _context.Stocks
                .Count(x => x.Quantity < 10);

            return View();
        }

        public JsonResult FilterData(string status)
        {
            var stocks = _context.Stocks.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                stocks = stocks.Where(x => x.Status == status);
            }

            var categoryData = stocks
                .GroupBy(x => x.Category)
                .Select(g => new { name = g.Key, count = g.Count() })
                .ToList();

            var statusData = stocks
                .GroupBy(x => x.Status)
                .Select(g => new { name = g.Key, count = g.Count() })
                .ToList();

            var handlerData = stocks
                .GroupBy(x => x.Handler)
                .Select(g => new { name = g.Key, count = g.Count() })
                .ToList();

            var factoryData = stocks
                .GroupBy(x => x.Factory)
                .Select(g => new { name = g.Key, count = g.Count() })
                .ToList();

            var products = stocks.Select(x => new
            {
                product = x.Product,
                quantity = x.Quantity,
                status = x.Status,
                category = x.Category,
                factory = x.Factory
            }).ToList();

            return Json(new
            {
                categoryData,
                statusData,
                handlerData,
                factoryData,
                products
            });
        }

        public IActionResult AccessDenied()
        {
            return View();
        }


    }
}
