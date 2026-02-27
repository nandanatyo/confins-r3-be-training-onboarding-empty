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
    public partial class Shipping : BaseEntity
    {
        [Key]
        [Column("SHIPPING_ID")]
        public long ShippingId { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime ShippingDt { get; set; }

        [Column("RECIVER_NAME")]
        [Required]
        public string ReciverName { get; set; }
        
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(Order_H.Shippings))]
        public virtual Order_H OrderHs { get; set; }
    }
}
