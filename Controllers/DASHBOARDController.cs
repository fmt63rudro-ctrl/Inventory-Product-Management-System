using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using INVENTORY.Models;

namespace INVENTORY.Controllers
{
    public class DASHBOARDController : Controller
    {
        private InventoryEntities db = new InventoryEntities();

        public ActionResult Index()
        {
            var vm = GetDashboardData();
            return View(vm);
        }

        private DashboardViewModel GetDashboardData()
        {
            var vm = new DashboardViewModel();
            vm.TotalProducts = db.Products.Count();
            vm.TotalStock = db.Stocks.Sum(s => (int?)(s.CurrentStock ?? (s.TotalIn - s.TotalOut))) ?? 0;
            vm.TotalSaleAmount = db.Sales.Select(s => (decimal?)(s.SaleQuantity * s.SellingPrice)).Sum() ?? 0m;
            vm.TodaySaleAmount = db.Sales
                .Where(s => DbFunctions.TruncateTime(s.SaleDate) == DbFunctions.TruncateTime(DateTime.Now))
                .Select(s => (decimal?)(s.SaleQuantity * s.SellingPrice)).Sum() ?? 0m;

            vm.LatestProducts = db.Products.Include(p => p.ProductType).OrderByDescending(p => p.ProductId).Take(5).ToList();
            vm.LatestSales = db.Sales.Include(s => s.Product).OrderByDescending(s => s.SaleId).Take(5).ToList();
            vm.LowStockProducts = db.Stocks
                                   .Where(st => (st.CurrentStock ?? (st.TotalIn - st.TotalOut)) <= 5)
                                   .Select(st => st.Product)
                                   .Distinct()
                                   .ToList();
            return vm;
        }

        // Partial summary reload
        public PartialViewResult SummaryPartial()
        {
            var vm = GetDashboardData();
            return PartialView(" DashboardSummary", vm);
        }

        // Add Stock
        [HttpPost]
        public JsonResult AddStock(int productId, int qty)
        {
            if (qty <= 0) return Json(new { ok = false, message = "Invalid quantity" });

            var stock = db.Stocks.FirstOrDefault(s => s.ProductId == productId);
            if (stock == null)
            {
                stock = new Stock { ProductId = productId, TotalIn = qty, TotalOut = 0, LastUpdated = DateTime.Now };
                db.Stocks.Add(stock);
            }
            else
            {
                stock.TotalIn += qty;
                stock.LastUpdated = DateTime.Now;
            }

            var product = db.Products.Find(productId);
            if (product != null) product.Quantity += qty;

            db.SaveChanges();
            return Json(new { ok = true, message = "Stock updated" });
        }

        // Quick Sale
        [HttpPost]
        public JsonResult QuickSale(int productId, int qty)
        {
            if (qty <= 0) return Json(new { ok = false, message = "Invalid quantity" });

            var stock = db.Stocks.FirstOrDefault(s => s.ProductId == productId);
            int currentStock = stock != null ? (stock.CurrentStock ?? (stock.TotalIn - stock.TotalOut)) : 0;

            if (qty > currentStock) return Json(new { ok = false, message = "Insufficient stock" });

            var product = db.Products.Find(productId);
            if (product == null) return Json(new { ok = false, message = "Product not found" });

            db.Sales.Add(new Sale
            {
                ProductId = productId,
                ProductTypeId = product.ProductTypeId,
                SaleQuantity = qty,
                SellingPrice = product.SellingPrice,
                SaleDate = DateTime.Now
            });

            if (stock != null) stock.TotalOut += qty;
            product.Quantity = Math.Max(0, product.Quantity - qty);

            db.SaveChanges();
            return Json(new { ok = true, message = "Sale recorded" });
        }

        // Quick Edit Product
        [HttpPost]
        public JsonResult QuickEditProduct(int productId, string name, decimal buyingPrice, decimal sellingPrice)
        {
            var p = db.Products.Find(productId);
            if (p == null) return Json(new { ok = false, message = "Product not found" });

            p.ProductName = name;
            p.BuyingPrice = buyingPrice;
            p.SellingPrice = sellingPrice;
            db.SaveChanges();
            return Json(new { ok = true, message = "Product updated" });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (Session["UserId"] == null)
            {
                filterContext.Result = new RedirectResult("~/Auth/Login");
            }
            base.OnActionExecuting(filterContext);
        }

    }
}
