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
        //relationship
        //1 to 1 ke order_h
        public Shipping()
        {
            //OrderHs = new OrderH();
        }
        //entity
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
        [StringLength(100)]
        public string ReciverName { get; set; }

        [Column("SHIPPING_STAT")]
        [Required]
        [StringLength(5)]
        public string ShippingStat { get; set; }

        // inverse property
        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.Shippings))]
        public virtual OrderH OrderHs { get; set; }
    }
}
