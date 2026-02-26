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
    [Table("ORDER_H")]
    public partial class OrderH : BaseEntity
    {
        public OrderH()
        {
            Ships = new Shipping();
            OrderDs = new HashSet<OrderD>();
        }
        [Key]
        [Column("ORDER_H_ID")]
        public long OrderHId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("ORDER_NO")]
        [Required]
        [StringLength(12)]
        public string OrderNo { get; set; }


        [Column("TOTAL_AMOUNT", TypeName = "decimal(17,2)")]
        [Required]
        public decimal TotalAmount { get; set; }


        [Column("ORDER_DT")]
        [Required]
        public DateTime OrderDT { get; set; }

        [InverseProperty(nameof(Shipping.OrderHs))]
        public virtual Shipping Ships { get; set; }


        [InverseProperty(nameof(OrderD.OrderHs))]
        public virtual ICollection<OrderD> OrderDs { get; set; }


    }
}
