using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Green_Bakery_Project.Models.Account
{
    [Table("UsersTable")]
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        [StringLength(20)]
        public string UserName { get; set; } = string.Empty;
        [Required]
        [StringLength(15)]
        public string Password { get; set; } = string.Empty;

    }
}