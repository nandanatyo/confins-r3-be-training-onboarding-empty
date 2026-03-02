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
    [Table("ORDER_H")]
    public partial class OrderH : BaseEntity
    {
        // Relationship
        public OrderH() 
        {
            OrderDs = new HashSet<OrderD>();
            Shippings = new HashSet<Shipping>();
        }
        // Entity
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
        public DateTime OrderDt { get; set; }

        [Column("ORDER_STAT")]
        [Required, StringLength(5)]
        public string OrderStat { get; set; }

        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }

        // Inverse Property
        [InverseProperty(nameof(OrderD.OrderHs))]
        public virtual ICollection<OrderD> OrderDs { get; set; }

        [InverseProperty(nameof(Shipping.OrderHs))]
        public virtual ICollection<Shipping> Shippings { get; set; }
    }
}
