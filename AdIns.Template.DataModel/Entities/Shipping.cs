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
    [Table("SHIPPING")]
    public partial class Shipping : BaseEntity
    {
        [Key]
        [Column("SHIPPING_ID")]
        public long ShippingId { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [ForeignKey(nameof(OrderHId))]

        //InverseProperty Shipping --> OrderH
        [InverseProperty(nameof(OrderH.ShippingHl))]
        public virtual OrderH OrderHl { get; set; }

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime ShippingDt { get; set; }

        [Column("RECEIVER_NAME")]
        [Required, StringLength(100)]
        public string ReceiverName { get; set; }

        [Column("SHIPPING_STAT")]
        [Required, StringLength(5)]
        public string ShippingStat { get; set; }
    }
}
