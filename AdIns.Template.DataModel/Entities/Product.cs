using AdIns.DataModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("PRODUCT")]
    [Index(nameof(CategoryId), Name = "IX_PRODUCT_CATEGORY")]
    public partial class Product : BaseEntity
    {
        public Product()
        {
            Product_Order_D = new HashSet<OrderD>();
        }

        [Key]
        [Column("PRODUCT_ID")]
        public long ProductId { get; set; }

        [Column("PRODUCT_CODE")]
        [Required, StringLength(20)]
        public string ProductCode { get; set; }

        [Column("PRODUCT_NAME")]
        [Required, StringLength(100)]
        public string ProductName { get; set; }

        [Column("STOCK")]
        [Required]
        public int Stock { get; set; }

        [Column("PRICE")]
        [Required]
        public decimal Price { get; set; }

        [Column("CATEGORY_ID")]
        [Required]
        public long CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }

        [InverseProperty(nameof(Wishlist.Wishlist_Products))]
        public virtual ICollection<Wishlist> Product_Wishlists { get; set; }

        [InverseProperty(nameof(OrderD.Order_D_Products))]
        public virtual ICollection<OrderD> Product_Order_D { get; set; }
    }
}
