using System;
using System.Collections.Generic;

namespace INVENTORY.Models
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalStock { get; set; }
        public decimal TotalSaleAmount { get; set; }
        public decimal TodaySaleAmount { get; set; }

        public List<Product> LatestProducts { get; set; }
        public List<Sale> LatestSales { get; set; }
        public List<Product> LowStockProducts { get; set; }
    }
}
