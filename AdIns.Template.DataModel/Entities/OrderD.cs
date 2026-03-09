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
    [Table("ORDER_D")]
    public partial class OrderD : BaseEntity
    {
        [Column("ORDER_D_ID")]
        [Key]
        public long OrderDId { get; set; }

        [Column("QTY")]
        [Required]
        public int Qty { get; set; }

        [Column("SUBTOTAL")]
        [Required]
        public decimal Subtotal { get; set; }

        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Product.Product_Order_D))]
        public virtual Product Products { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.OrderH_Order_D))]
        public virtual OrderH Order_H_Ids { get; set; }

    }
}
