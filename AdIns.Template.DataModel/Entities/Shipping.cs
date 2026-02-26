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
    [Table("SHIPPING")]
    public partial class Shipping : BaseEntity
    {
        // m-1 order_h
        [Column("SHIPPING_ID")]
        [Key]
        public long ShippingId { get; set; }

        [Column("ORDER_H_ID")]
        public long OrderHId { get; set; }

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime Shipping_Dt { get; set; }

        [Column("RECIVER_NAME")]
        [Required]
        [StringLength(100)]
        public string ReciverName { get; set; }

        [Column("SHIPPING_STAT")]
        [Required]
        [StringLength(5)]
        public string ShippingStat { get; set; }

        [InverseProperty(nameof(Entities.OrderH.Shippings))]
        [ForeignKey(nameof(OrderHId))]
        public virtual OrderH OrderH { get; set; }
    }
}
