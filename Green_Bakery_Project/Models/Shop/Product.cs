using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Green_Bakery_Project.Models.Shop
{
    [Table("ProductsTable")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        [StringLength(20)]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        [StringLength(10)]
        public string ProductPrice { get; set; } = string.Empty;
        [StringLength(50)]
        public string ProductInfo { get; set; } = string.Empty;
        public Boolean ProductStatus { get; set; }
        [Range(0, int.MaxValue)]
        public int ProductStock { get; set; }
        public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
    }
}