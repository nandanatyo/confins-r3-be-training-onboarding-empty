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
        public Product()
        {
            Order_Ds = new HashSet<OrderD>();
            WishlistB = new HashSet<Wishlist>();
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
        public int Stock {  get; set; }

        [Column("PRICE")]
        [Required]
        public decimal Price { get; set; }

        [Column("CATEGORY_ID")]
        [Required]
        public long CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]

        //InverseProperty product --> Category
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }

        //InverseProperty OrderD --> Product
        [InverseProperty(nameof(OrderD.Products))]
        public virtual ICollection<OrderD> Order_Ds { get; set; }

        //InverseProperty Wishlist --> Product
        [InverseProperty(nameof(Wishlist.Products))]
        public virtual ICollection<Wishlist> WishlistB { get; set; }
    }
}
