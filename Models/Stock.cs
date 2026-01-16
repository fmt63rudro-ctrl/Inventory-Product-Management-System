namespace INVENTORY.Models
{
    using System;
    
    
    public partial class Stock
    {
        public int StockId { get; set; }
        public int ProductId { get; set; }
        public int TotalIn { get; set; }
        public int TotalOut { get; set; }
        public Nullable<int> CurrentStock { get; set; }
        public DateTime LastUpdated { get; set; }
    
        public virtual Product Product { get; set; }
    }
}
