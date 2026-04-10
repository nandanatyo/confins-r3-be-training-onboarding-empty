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
            OrderDs = new HashSet<OrderD>();
        }
        [Key]
        [Column("ORDER_H_ID")]
        public long OrderHId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [ForeignKey(nameof(CustId))]

        //InverseProperty OrderH --> Cust
        [InverseProperty(nameof(Cust.OrderHs))]
        public virtual Cust Custs { get; set; }

        [Column("ORDER_NO")]
        [Required, StringLength(12)]
        public string OrderNo { get; set; }

        [Column("TOTAL_AMOUNT", TypeName = "numeric(17,2)")]
        [Required]
        public decimal TotalAmount { get; set; }

        [Column("ORDER_DT")]
        [Required]
        public DateTime OrderDt { get; set; }

        [Column("ORDER_STAT")]
        [Required, StringLength(5)]
        public string OrderStat { get; set; }

        //InverseProperty OrderH --> OrderD
        [InverseProperty(nameof(OrderD.OrderHo))]
        public virtual ICollection<OrderD> OrderDs { get; set; }

        //InverseProperty OrderH --> Shipping
        [InverseProperty(nameof(Shipping.OrderHl))]
        public virtual Shipping ShippingHl { get; set; }
    }
}
