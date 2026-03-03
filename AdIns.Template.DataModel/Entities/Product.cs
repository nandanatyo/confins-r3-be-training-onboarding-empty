using AdIns.DataModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("product")]
    public partial class Product : BaseEntity
    {
        [Key]
        [Column("product_id")]
        public long ProductId { get; set; }

        [Column("product_code")]
        [Required]
        [StringLength(20)]
        public string ProductCode { get; set; }

        [Column("product_name")]
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }

        [Column("stock")]
        [Required]
        public int Stock { get; set; }

        [Column("price")]
        [Required]
        public decimal Price { get; set; }

        [Column("category_id")]
        [Required]
        public long CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }
    }
}