using AdIns.DataModel;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ORDER_D")]
    public partial class OrderD : BaseEntity
    {
        // Entity
        [Key]
        [Column("ORDER_D_ID")]
        public long OrderDId { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }

        [Column("QTY")]
        [Required]
        public long Qty { get; set; }

        [Column("SUBTOTAL", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Subtotal { get; set; }

        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }

        // Inverse property
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.OrderDetail))]
        public virtual OrderH OrderHeader { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Product.OrderDetail))]
        public virtual Product Products { get; set; }
    }
}

