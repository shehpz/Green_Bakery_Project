using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Green_Bakery_Project.Models.Account;

namespace Green_Bakery_Project.Models.Shop
{
    [Table("OrdersTable")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public virtual User Customer { get; set; }

        public int Quantity { get; set; }
        public String Address { get; set; }
        public Boolean IsGift { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
