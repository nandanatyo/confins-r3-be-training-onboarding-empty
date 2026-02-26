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
        //Relationship
        //1 to many -> OrderD
        public OrderH()
        {
            OrderDetails = new HashSet<OrderD>();
            Shippings = new HashSet<Shipping>();
        }

        //Entity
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

        //inverse property
        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.Orders))]
        public virtual Cust Custs { get; set; }

        [InverseProperty(nameof(OrderD.OrderHeader))]
        public virtual ICollection<OrderD> OrderDetails { get; set; }

        [InverseProperty(nameof(Shipping.OrderHeader))]
        public virtual ICollection<Shipping> Shippings { get; set; }
    }
}
