namespace INVENTORY.Models
{
    using System;
    
    public partial class Sale
    {
        public int SaleId { get; set; }
        public int ProductId { get; set; }
        public int ProductTypeId { get; set; }
        public int SaleQuantity { get; set; }
        public decimal SellingPrice { get; set; }
        public DateTime SaleDate { get; set; }
    
        public virtual Product Product { get; set; }
        public virtual ProductType ProductType { get; set; }
    }
}
