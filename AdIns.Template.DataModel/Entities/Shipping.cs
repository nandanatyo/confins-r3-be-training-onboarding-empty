using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("SHIPPING")]
    public partial class Shipping : BaseEntity
    {

        [Column("SHIPPING_ID")]
        [Key]
        public long ShippinId { get; set; }

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime ShippingDt { get; set; }

        [Column("RECIVER_NAME")]
        [Required,StringLength(100)]
        public string ReciverName { get; set; }

        [Column("SHIPPING_STAT")]
        [Required,StringLength(5)]
        public string ShippingStat { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.OrderH_Shipping))]
        public virtual OrderH Shipping_OrderHIds{ get; set; }

    }
}
