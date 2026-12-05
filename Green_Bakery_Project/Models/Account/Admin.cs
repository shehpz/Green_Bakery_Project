using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Green_Bakery_Project.Models.Account
{
    [Table("AdminsTable")]
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }
        [Required]
        [StringLength(20)]
        public String Username { get; set; } = string.Empty;
        [Required]
        [StringLength(20)]
        public String Password { get; set; } = string.Empty;
    }
}