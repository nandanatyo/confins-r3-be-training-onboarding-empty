using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("WISHLIST")]
    public partial class Wishlist : BaseEntity
    {
        [Key]
        [Column("WISHLIST_ID")]
        public long WishlistID { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustID { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductID { get; set; }

        [ForeignKey(nameof(CustID))]
        [InverseProperty(nameof(Cust.Wishlists))]
        public virtual Cust Custs { get; set; }

        [ForeignKey(nameof(ProductID))]
        [InverseProperty(nameof(Product.Wishlists))]
        public virtual Product Products { get; set; }



    }
}
