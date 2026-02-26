using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("SHIPPING")]
    public partial class Shipping : BaseEntity
    {
        public Shipping()
        {
            OrderHs = new OrderH();
        }

        [Key]
        [Column("SHIPPING_ID")]
        public long ShipId { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime ShipDT { get; set; }


        [Column("RECIVER_NAME")]
        [Required]
        public DateTime ReciverName { get; set; }


        [Column("SHIPPING_STAT")]
        [Required]
        public DateTime ShipStat { get; set; }

        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.Ships))]
        public virtual OrderH OrderHs { get; set; }

    }
}
