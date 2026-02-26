using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using Amazon.Runtime.Internal;

namespace AdIns.Template.DataModel.Entities
{
    [Table("WISHLIST")]
    public partial class Wishlist : BaseEntity
    {
        // Relationship
        // Entity
        [Key]
        [Column("WISHLIST_ID")]
        public long WishlistId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }

        // Inverse Property
        [InverseProperty(nameof(Cust.Wishlists))]
        public virtual Cust Custs { get; set; }

        [InverseProperty(nameof(Product.Wishlists))]
        public virtual Product Products { get; set; }
    }
}
