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
            Order_H_Order_D = new HashSet<OrderD>();
        }

        [Key]
        [Column("ORDER_H_ID")]
        public long OrderHId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Cust_Orders_H))]
        public virtual Cust Order_H_Custs { get; set; }

        //OrderNo
        [Column("ORDER_NO")]
        [Required, StringLength(12)]
        public string OrderNo { get; set; }

        [Column("ORDER_DT")]
        [Required]
        public DateTime OrderDt { get; set; }

        [Column("TOTAL_AMOUNT")]
        [Required]
        public decimal TotalAmount { get; set; }

        [Column("ORDER_STAT")]
        [Required, StringLength(5)]
        public string OrderStat { get; set; }

        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }

        //Icollection
        [InverseProperty(nameof(Shipping.Shipping_Order_H))]
        public virtual ICollection<Shipping> Order_H_Shipping { get; set; }

        [InverseProperty(nameof(OrderD.Order_D_Order_H))]
        public virtual ICollection<OrderD> Order_H_Order_D { get; set; }
    }
}
