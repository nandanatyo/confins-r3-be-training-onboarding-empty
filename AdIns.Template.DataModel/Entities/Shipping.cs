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

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime IdentityTypeCode { get; set; }
        
        [Column("RECIVER_NAME")]
        [Required]
        [StringLength(100)]
        public string ReciverName { get; set; }
        
        [Column("SHIPPING_STAT")]
        [Required]
        [StringLength(5)]
        public string ShippingStat { get; set; }

        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.Shippings))]
        public virtual OrderH OrderHs { get; set; }
    }
}
