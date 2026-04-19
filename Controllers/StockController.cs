using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using SuperMarketInventory.Data;
using SuperMarketInventory.Models;


namespace SuperMarketInventory.Controllers
{
    public class StockController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public StockController(ApplicationDbContext context,
                       UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        // Main table
        [Authorize(Roles = "Admin,StockManager")]
        public IActionResult Index(string searchString, string sortField, string sortDirection, bool isPartial = false)
        {
            var stocks = _context.Stocks.AsQueryable();

            // SEARCH
            if (!string.IsNullOrEmpty(searchString))
            {
                stocks = ApplySearch(stocks, searchString);
            }

            // DEFAULT SORT 
            sortField ??= "product";
            sortDirection ??= "asc";

            // SORT
            stocks = ApplySort(stocks, sortField, sortDirection);

            var result = stocks.ToList();

            // 🔥 AUTO UPDATE STATUS
            foreach (var stock in result)
            {
                var newStatus = GetStatus(stock);

                if (stock.Status != newStatus)
                {
                    stock.Status = newStatus;
                }
            }

            _context.SaveChanges();


            if (isPartial)
            {
                return PartialView("_StockTable", result);
            }

            return View(result);
        }

        // Data Entry Page
        [Authorize(Roles = "Admin,StockHandler")]
        public IActionResult Create()
        {
            ViewBag.Drafts = _context.StockDrafts.ToList();
            return View();
        }

        // Create Data (Data Entry)
        [HttpPost]
        public async Task<IActionResult> Create(Stock stock)
        {
            if (ModelState.IsValid)
            {
                // AUTO STATUS
                stock.Status = GetStatus(stock);

                var user = await _userManager.GetUserAsync(User);

                var firstName = user?.Fullname?.Split(' ')[0] ?? "Unknown";

                stock.Handler = firstName;


                _context.Stocks.Add(stock);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View();
        }

        // Add Data to Draft Table (Data Entry)
        [Authorize(Roles = "Admin,StockHandler")]
        [HttpPost]
        public async Task<IActionResult> AddDraft(StockDraft draft)
        {
            if (ModelState.IsValid)
            {
                draft.Status = GetStatus(new Stock
                {
                    Quantity = draft.Quantity,
                    Expiry = draft.Expiry
                });

                var user = await _userManager.GetUserAsync(User);
                var firstName = user?.Fullname?.Split(' ')[0] ?? "Unknown";

                draft.Handler = firstName;


                _context.StockDrafts.Add(draft);
                _context.SaveChanges();

            }

            return RedirectToAction("Create");
        }

        // Submit Data from Draft Table to Main Table (Data Entry)
        [Authorize(Roles = "Admin,StockHandler")]
        [HttpPost]
        public IActionResult SubmitAll()
        {
            var drafts = _context.StockDrafts.ToList();

            foreach(var d in drafts)
            {
                var stock = new Stock
                {
                    Product = d.Product,
                    Quantity = d.Quantity,
                    Price = d.Price,
                    Category = d.Category,
                    Expiry = d.Expiry,
                    Factory = d.Factory,
                    Status = GetStatus(new Stock
                    {
                        Quantity = d.Quantity,
                        Expiry = d.Expiry
                    }),

                    Handler = d.Handler
                };

                _context.Stocks.Add(stock);
            }

            _context.StockDrafts.RemoveRange(drafts);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Delete Function (Data Entry)
        public IActionResult DeleteDraft(int id)
        {
            var draft = _context.StockDrafts.Find(id);
            if (draft != null)
            {
                _context.StockDrafts.Remove(draft);
                _context.SaveChanges();
            }

            return RedirectToAction("Create");
        }

        // Status
        private string GetStatus(Stock stock)
        {
            if (stock.Expiry < DateTime.Now)
                return "Expired";

            if (stock.Quantity == 0)
                return "No Stock";

            if (stock.Quantity < 20)
                return "Low Stock";

            return "On Stock";
        }


        // Edit Function (Main Table)
        public IActionResult Edit(int id)
        {
            var stock = _context.Stocks.Find(id);

            return View(stock);
        }


        // Edit Button Function (Main Table)
        [HttpPost]
        public IActionResult Edit(Stock stock)
        {
            // AUTO STATUS
            stock.Status = GetStatus(stock);

            // KEEP handler (or set again)
            stock.Handler = "Admin";

            _context.Stocks.Update(stock);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        // Delete Button Function (Main Table)
        public IActionResult DeleteConfirmed(int id)
        {
            var stock = _context.Stocks.Find(id);

            if(stock != null)
            {
                _context.Stocks.Remove(stock);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Search Function, just for building query (Main Table)
        private IQueryable<Stock> ApplySearch(IQueryable<Stock> stocks, string searchString)
        {

            return stocks.Where(s =>
                s.Product.Contains(searchString) ||
                s.Category.Contains(searchString) ||
                s.Status.Contains(searchString) ||
                s.Factory.Contains(searchString) ||
                s.Handler.Contains(searchString) ||
                s.Price.ToString().Contains(searchString) ||
                s.Quantity.ToString().Contains(searchString)
            );

        }

        // Sort Function (Main Table)
        private IQueryable<Stock> ApplySort(IQueryable<Stock> stocks, string field, string direction)
        {
            bool isAsc = direction == "asc";

            return field.ToLower() switch
            {
                "product" => isAsc ? stocks.OrderBy(s => s.Product) : stocks.OrderByDescending(s => s.Product),
                "price" => isAsc ? stocks.OrderBy(s => s.Price) : stocks.OrderByDescending(s => s.Price),
                "quantity" => isAsc ? stocks.OrderBy(s => s.Quantity) : stocks.OrderByDescending(s => s.Quantity),
                "category" => isAsc ? stocks.OrderBy(s => s.Category) : stocks.OrderByDescending(s => s.Category),
                "status" => isAsc ? stocks.OrderBy(s => s.Status) : stocks.OrderByDescending(s => s.Status),
                "factory" => isAsc ? stocks.OrderBy(s => s.Factory) : stocks.OrderByDescending(s => s.Factory),
                "handler" => isAsc ? stocks.OrderBy(s => s.Handler) : stocks.OrderByDescending(s => s.Handler),
                "expiry" => isAsc ? stocks.OrderBy(s => s.Expiry) : stocks.OrderByDescending(s => s.Expiry),

                _ => stocks.OrderBy(s => s.Product)
            };
        }


    }
}
