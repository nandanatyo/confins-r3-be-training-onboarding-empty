using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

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
        public long Order_H_Id { get; set; }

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

        
        public virtual OrderH OrderHs { get; set; }
    }
}