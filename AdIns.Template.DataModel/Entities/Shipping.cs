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
        public long Shipping_Id { get; set; }

        [Column("ORDER_H_ID")]
        [Required]
        public long Order_H_Id { get; set; }

        [Column("SHIPPING_DT")]
        [Required]
        public DateTime Shipping_Dt { get; set; }

        [Column("RECIVER_NAME")]
        [Required]
        public string Reciver_Name { get; set; }
        
        [ForeignKey(nameof(Order_H_Id))]
        [InverseProperty(nameof(Order_H.Shippings))]
        public virtual Order_H Order_Hs { get; set; }
    }
}
