using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("WISHLIST")]
    public partial class Wishlist : BaseEntity
    {
        [Key]
        [Column("WISHLIST_ID")]
        public long WishlistId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long Cust_Id { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long Product_Id { get; set; }

        
        public virtual Cust Customers { get; set; }
        public virtual Product Products { get; set; }
    }
}