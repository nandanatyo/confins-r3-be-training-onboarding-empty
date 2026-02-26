using AdIns.DataModel;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("PRODUCT")]
    public partial class Product: BaseEntity
	{
        // Relationship
        // Butuh foreign key dan inverse properties

        // Entity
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

        [Column("PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Price { get; set; }

        [Column("CATEGORY_ID")]
        [Required]
        public long CategoryId { get; set; }

        // Inverse property
        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Category.Products))]
        public virtual Category Categories { get; set; }

        [InverseProperty(nameof(Wishlist.Products))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }

        [InverseProperty(nameof(OrderD.Products))]
        public virtual ICollection<OrderD> OrderDetail { get; set; }
    }
}

