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
    [Table("ORDER_D")]
    public partial class OrderD : BaseEntity
    {
        // m-1 order_h
        // m-1 product ignore
        [Column("ORDER_D_ID")]
        [Key]
        public long OrderDId { get; set; }

        [Column("Order_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [Column("Product_ID")]
        [Required]
        public long ProductId { get; set; }

        [Column("QTY")]
        [Required]
        public int Qty { get; set; }

        [Column("SUBTOTAL", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Subtotal { get; set; }

        [Column("NOTES")]
        [Required]
        [StringLength(4000)]
        public string Notes { get; set; }

        [InverseProperty(nameof(Entities.OrderH.OrderDs))]
        [ForeignKey(nameof(OrderHId))]
        public virtual OrderH OrderH { get; set; }
    }
}
