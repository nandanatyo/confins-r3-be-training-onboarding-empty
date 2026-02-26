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
    [Table("PRODUCT")]
    public partial class Product : BaseEntity
    {
        //Relationship
        //1 to many -> Wishlist, OrderDetails
        public Product()
        {
            Wishlists = new HashSet<Wishlist>();
            OrderDetails = new HashSet<OrderD>();
        }

        //Entity
        [Key]
        [Column("PRODUCT_ID")]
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
        public long Stock { get; set; }

        [Column("PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Price { get; set; }

        [Column("CATEGORY_ID")]
        [Required]
        public long CategoryId { get; set; }

        //inverse property
        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }

        [InverseProperty(nameof(Wishlist.Products))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }

        [InverseProperty(nameof(OrderD.OrderProduct))]
        public virtual ICollection<OrderD> OrderDetails { get; set; }
    }
}
