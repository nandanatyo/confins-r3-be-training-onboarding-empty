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
    [Table("ORDER_H")]
    public partial class OrderH : BaseEntity
    {
        // m-1 cust ignore
        // 1-m order_d
        // 1-m shipping
        public OrderH()
        {
            OrderDs = new HashSet<OrderD>();
            Shippings = new HashSet<Shipping>();
        }
        [Column("ORDER_H_ID")]
        [Key]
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
        public DateTime OrderDt { get; set; }

        [Column("ORDER_STAT")]
        [Required]
        [StringLength(5)]
        public string OrderStat { get; set; }

        [Column("NOTES")]
        [Required]
        [StringLength(4000)]
        public string Notes { get; set; }


        [InverseProperty(nameof(OrderD.OrderH))]
        public virtual ICollection<OrderD> OrderDs { get; set; }

        [InverseProperty(nameof(Entities.Shipping.OrderH))]
        public virtual ICollection<Shipping> Shippings { get; set; }
    }
}
