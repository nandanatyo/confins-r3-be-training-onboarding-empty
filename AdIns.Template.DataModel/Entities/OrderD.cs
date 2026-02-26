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
        public int Qty { get; set; }

        [Column("SUBTOTAL", TypeName = "numeric(17,2)")]
        [Required]
        public decimal Subtotal { get; set; }

        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }

   
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(Entities.OrderH.OrderDs))]
        public virtual OrderH OrderH { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; }
    }
}
