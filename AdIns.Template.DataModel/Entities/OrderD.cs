using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ORDER_D")]
    public partial class OrderD : BaseEntity
    {
        //Relationship
        //Entity
        [Key]
        [Column("ORDER_D_ID")]
        public long OrderDId { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [Column("PRODUCT_ID")]
        [Required]
        public long ProductID { get; set; }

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

        //Inverse property
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.OrderDs))]
        public virtual OrderH OrderHs { get; set; }
    }
}
