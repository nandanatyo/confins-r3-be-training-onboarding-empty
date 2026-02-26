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
    public partial class WishList : BaseEntity
    {
        [Key]
        [Column("WISHLIST_ID")]
        public long WishListId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }


        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.WishLists))]
        public virtual Cust Custs { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Product.WishLists))]
        public virtual Product Products  { get; set; }
    }
}
