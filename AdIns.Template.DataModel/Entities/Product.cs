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
    [Table("PRODUCT")]
    public partial class Product : BaseEntity
    {
        // m-1 category
        // 1-m wishlist
        // 1-m order_d ignore
        public Product()
        {
            Wishlists = new HashSet<Wishlist>();
        }

        [Column("PRODUCT_ID")]
        [Key]
        public long ProductId { get; set; }

        [Column("PRODUCT_CODE")]
        [Required]
        [StringLength(20)]
        public string ProductCode { get; set; }

        [Column("PRODUCT_NAME")]
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Column("STOCK")]
        [Required]
        public int Stock { get; set; }

        [Column("PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Price { get; set; }

        [Column("CATEGORY_ID")]
        [Required]
        public long CategoryId { get; set; }

        [InverseProperty(nameof(Entities.Category.Products))]
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        [InverseProperty(nameof(Wishlist.Product))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
