
namespace INVENTORY.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public partial class Product
    {
        public Product()
        {
            this.Sales = new HashSet<Sale>();
            this.Stocks = new HashSet<Stock>();
        }
    
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Picture { get; set; }
        public int ProductTypeId { get; set; }
        public decimal BuyingPrice { get; set; }
        public decimal SellingPrice { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, 100000, ErrorMessage = "Quantity cannot be negative")]
        public int Quantity { get; set; }
    
        public virtual ProductType ProductType { get; set; }
        public virtual ICollection<Sale> Sales { get; set; }
        public virtual ICollection<Stock> Stocks { get; set; }
    }
}
