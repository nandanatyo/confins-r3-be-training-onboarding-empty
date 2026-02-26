using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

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
        public long Order_H_Id { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long Product_Id { get; set; }

        [Column("QTY")]
        [Required]
        public int Qty { get; set; }

        [Column("SUBTOTAL", TypeName = "numeric(17,2)")]
        [Required]
        public decimal Subtotal { get; set; }

        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }

        public virtual OrderH OrderHs { get; set; }
        public virtual Product Products { get; set; }
    }
}