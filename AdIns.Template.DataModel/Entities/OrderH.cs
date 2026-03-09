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
            OrderH_Order_D = new HashSet<OrderD>();
            OrderH_Shipping = new HashSet<Shipping>();
        }
        [Column("ORDER_H_ID")]
        [Key]
        public long OrderHId { get; set; }

        [Column("ORDER_NO")]
        [Required,StringLength(12)]
        public string OrderNo { get; set; }

        [Column("TOTAL_AMOUNT")]
        [Required]
        public decimal TotalAmount { get; set; }

        [Column("ORDER_DT")]
        [Required]
        public DateTime OrderDt { get; set; }

        [Column("ORDER_STAT")]
        [Required,StringLength(10)]
        public string OrderStat { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }
        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.OrderH_CustId))]
        public virtual Cust OrderH_Custs { get; set; }

        // inverse OrderD OrderH
        [InverseProperty(nameof(OrderD.Order_H_Ids))]
        public virtual ICollection<OrderD> OrderH_Order_D{ get; set; }

        // inverse Shipping OrderH
        [InverseProperty(nameof(Shipping.Shipping_OrderHIds))]
        public virtual ICollection<Shipping> OrderH_Shipping { get; set; }


       
    }
}
