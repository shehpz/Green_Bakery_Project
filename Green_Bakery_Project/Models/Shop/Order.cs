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

        public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();
    }

    [Table("ProductOrders")]
    public class OrderProduct
    {
        [Key, Column("Order_OrderId", Order = 0)]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Key, Column("Product_ProductId", Order = 1)]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [Column("Quantity")]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }
}
