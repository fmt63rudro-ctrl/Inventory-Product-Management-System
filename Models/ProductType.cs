namespace INVENTORY.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public partial class ProductType
    {
        public ProductType()
        {
            this.Products = new HashSet<Product>();
            this.Sales = new HashSet<Sale>();
        }
    
        public int ProductTypeId { get; set; }
        [Required(ErrorMessage = "TypeName is required")]
        [Range(0, 100000, ErrorMessage = "TypeName cannot be negative")]
        public string TypeName { get; set; }
    
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<Sale> Sales { get; set; }
    }
}
