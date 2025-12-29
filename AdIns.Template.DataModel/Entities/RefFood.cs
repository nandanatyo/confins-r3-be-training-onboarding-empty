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
    [Table("REF_FOOD")]
    public partial class RefFood : BaseEntity
    {
        [Key]
        [Column("REF_FOOD_ID")]
        public long RefFoodId { get; set; }

        [Column("REF_FOOD_CODE")]
        [Required, StringLength(20)]
        public string RefFoodCode { get; set; }

        [Column("REF_FOOD_NAME")]
        [Required, StringLength(100)]
        public string RefFoodName { get; set; }

        [Column("REF_FOOD_PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal RefFoodPrice { get; set; }

        [Column("REF_FOOD_TYPE")]
        [Required, StringLength(100)]
        public string RefFoodType { get; set; }



    }
}
