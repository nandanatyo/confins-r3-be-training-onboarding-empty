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
    public partial class Wishlist: BaseEntity
    {

        // relationship


        // entity
        [Key]
        [Column("WISHLIST_ID")]

        public long WishlistId { get; set; }

        [Column("CUST_ID")]
        [Required]

        public long CustId { get; set; }

        [Column("Product_ID")]
        [Required]

        public long ProductId { get; set; }

        // Inverse property
        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Wishlists))]

        public virtual Cust Custs { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Product.Wishlists))]

        public virtual Product Products { get; set; }
    }
}
