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
    public partial class Order_H
    {
        public Order_H()
        {
            Order_Ds = new HashSet<Order_D>();
            Shippings = new HashSet<Shipping>();
        }
        [Key]
        [Column("ORDER_H_ID")]
        public long Order_H_Id { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long Cust_Id { get; set; }

        [Column("ORDER_NO")]
        [Required]
        [StringLength(12)]
        public string Order_No { get; set; }

        [Column("TOTAL_AMOUNT", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Total_Amount { get; set; }

        [Column("ORDER_DT")]
        [Required]
        public DateTime Order_Dt { get; set; }

        [InverseProperty(nameof(Order_D.Order_Hs))]
        public virtual ICollection<Order_D> Order_Ds { get; set; }

        [InverseProperty(nameof(Shipping.Order_Hs))]
        public virtual ICollection<Shipping> Shippings { get; set; }
    }
}
