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
        public long WishlistId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Custs_Wishlist))]
        public virtual Cust Wishlist_Custs { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Product.Products_Wishlist))]
        public virtual Product Wishlist_Products { get; set; }
    }
}
