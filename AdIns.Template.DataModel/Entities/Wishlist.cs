using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("WISHLIST")]
    public partial class Wishlist : BaseEntity
    {
        [Key]
        [Column("WISHLIST_ID")]
        public long Wishlist_Id { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long Cust_Id { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long Product_Id { get; set; }

        [ForeignKey(nameof(Cust_Id))]
        [InverseProperty(nameof(Cust.Wishlists))]
        public virtual Cust Custs { get; set; }

        [ForeignKey(nameof(Product_Id))]
        [InverseProperty(nameof(Product.Wishlists))]
        public virtual Product Products { get; set; }
    }
}
