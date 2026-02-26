

using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("PRODUCT")]
    public partial class Product : BaseEntity
    {
        [Key]
        [Column("PRODUCT_ID")]
        public long ProductId
        {
            get; set;
        }

        [Column("PRODUCT_NAME")]
        [Required]
        [StringLength(100)]
        public int ProductName {  get; set; }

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



    }
}
