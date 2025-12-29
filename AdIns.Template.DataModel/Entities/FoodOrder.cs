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
    [Table("FOOD_ORDER")]
    public partial class FoodOrder : BaseEntity
    {
        //OrderDId
        [Key]
        [Column("FOOD_ORDER_ID")]
        public long FoodOrderId { get; set; }

        //OrderHId
        [Column("REF_FOOD_ID")]
        [Required]
        public long RefFoodId { get; set; }

        //OrderHId
        [Column("QTY")]
        [Required]
        public int Qty { get; set; }


        [Column("STATUS")]
        [Required, StringLength(20)]
        public string Status { get; set; }

        [Column("ISPAID")]
        [Required]
        public bool IsPaid { get; set; }

        //Subtotal
        [Column("SUBTOTAL", TypeName = "decimal(17,2)")]
        [Required]
        public decimal Subtotal { get; set; }
    }
}
