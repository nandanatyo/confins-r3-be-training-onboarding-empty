using AdIns.DataModel;
using NPOI.POIFS.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ORDERD")]
    public partial class OrderD : BaseEntity
    {

        // relationship


        // entity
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

        [Column("SUBTOTAL")]
        [Required]

        public decimal Subtotal { get; set; }

        [Column("NOTES")]
        [Required]
        [StringLength(4000)]

        public string Notes { get; set; }

        // Inverse property
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.OrderDs))]

        public virtual OrderH OrderHs { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(ChildOrderDs))]
        public virtual OrderD ParentOrderDs { get; set; }

        [InverseProperty(nameof(ParentOrderDs))]
        public virtual ICollection<OrderD> ChildOrderDs { get; set; }



    }
}
