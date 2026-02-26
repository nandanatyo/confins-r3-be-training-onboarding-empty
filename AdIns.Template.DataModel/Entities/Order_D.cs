using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ORDER_D")]
    public partial class Order_D : BaseEntity
    {
        [Key]
        [Column("ORDER_D_ID")]
        public long Order_D_Id { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long Order_H_Id { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long Product_Id { get; set; }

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

        [ForeignKey(nameof(Order_H_Id))]
        [InverseProperty(nameof(Order_H.Order_Ds))]
        public virtual Order_H Order_Hs { get; set; }
    }
}
