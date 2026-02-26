using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DataModel.Entities
{
    [Table("WISHLIST")]
    public partial class Wishlist : BaseEntity
    {
        // m-1 cust
        // m-1 product
        [Column("WISHLIST_ID")]
        [Key]
        public long WishlistId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }

        [InverseProperty(nameof(Cust.Wishlists))]
        [ForeignKey(nameof(CustId))]
        public virtual Cust Customer { get; set; }

        [InverseProperty(nameof(Entities.Product.Wishlists))]
        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; }
    }
}
