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
    [Table("ORDER_D")]
    public partial class OrderD : BaseEntity
    {

        //OrderDId
        [Key]
        [Column("ORDER_D_ID")]
        public long OrderDId { get; set; }

        //OrderHId
        [Column("ORDER_H_ID")]
        [Required]
        public long OrderHId { get; set; }

        [ForeignKey(nameof(OrderHId))]
        [InverseProperty(nameof(OrderH.Order_H_Order_D))]
        public virtual OrderH Order_D_Order_H { get; set; }

        //ProductId
        [Column("PRODUCT_ID")]
        [Required]
        public long ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Product.Product_Order_D))]
        public virtual Product Order_D_Products { get; set; }

        //Quantity
        [Column("QTY")]
        [Required]
        public int Qty { get; set; }

        //Subtotal
        [Column("SUBTOTAL")]
        [Required]
        public decimal Subtotal { get; set; }

        //Notes
        [Column("NOTES")]
        [StringLength(4000)]
        public string Notes { get; set; }
    }
}
