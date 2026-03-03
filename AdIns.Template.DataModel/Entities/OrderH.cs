using AdIns.DataModel;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ORDER_H")]
    public partial class OrderH : BaseEntity
    {
        public OrderH()
        {
            OrderDetail = new List<OrderD>();
        }

        // Entity
        [Key]
        [Column("ORDER_H_ID")]
        public long OrderHId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("ORDER_NO")]
        [Required, StringLength(12)]
        public string OrderNo { get; set; }

        [Column("TOTAL_AMOUNT", TypeName = "decimal(17,2)")]
        [Required]
        public long TotalAmount { get; set; }

        [Column("ORDER_DT")]
        [Required]
        public DateTime OrderDt { get; set; }

        // Inverse property
        [InverseProperty(nameof(OrderD.OrderHeader))]
        public virtual ICollection<OrderD> OrderDetail { get; set; }

        [InverseProperty(nameof(Shipping.OrderHeader))]
        public virtual ICollection<Shipping> Shippings { get; set; }

        [ForeignKey(nameof(CustId))]
        [InverseProperty(nameof(Cust.OrderHeader))]
        public virtual Cust Customer { get; set; }
    }
}

