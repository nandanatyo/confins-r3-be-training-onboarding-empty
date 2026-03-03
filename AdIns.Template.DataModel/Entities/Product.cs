

using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("PRODUCT")]
    public partial class Product : BaseEntity
    {

        public Product() 
        { 
            Wishlists = new HashSet<Wishlist>();
        }
        [Key]
        [Column("PRODUCT_ID")]
        public long ProductId
        {
            get; set;
        }

        [Column("PRODUCT_CODE")]
        [Required]
        [StringLength(20)]
        public string ProductCode { get; set; }


        [Column("PRODUCT_NAME")]
        [Required]
        [StringLength(100)]
        public string ProductName {  get; set; }

        [Column("STOCK")]
        [Required]
        public int Stock { get; set; }

        [Column("PRIZE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal  Price { get; set; }

        [Column("CATEGORY_ID")]
        [Required]
        public long CategoryId { get; set; }


        //inverse property
        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }

        public virtual ICollection<Wishlist> Wishlists { get; set; }



    }
}
