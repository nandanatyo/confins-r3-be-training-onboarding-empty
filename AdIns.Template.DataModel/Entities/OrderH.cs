using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.POIFS.Properties;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ORDER_H")]
    public partial class OrderH : BaseEntity
    {
        //Relationship
        //One to many ke order d
        public OrderH()
        {
            OrderDs = new HashSet<OrderD>();
            Shippings = new Shipping();
        }
        //Entity
        [Key]
        [Column("ORDER_H_ID")]
        public long OrderDId { get; set; }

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

        //Inverse property
        [InverseProperty(nameof(OrderD.OrderHs))]
        public virtual ICollection<OrderD> OrderDs { get; set; }

     
        [InverseProperty(nameof(Shipping.OrderHs))]
        public virtual Shipping Shippings { get; set; }
    }
}
