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
    [Table("CUST_DISCOUNT")]
    public partial class CustDiscount : BaseEntity
    {
        [Key]
        [Column("CUST_DISCOUNT_ID")]
        public long CustDiscountId { get; set; }

        [Column("CUST_ID")]
        [Required]
        public long CustId { get; set; }

        [Column("DISCOUNT_VALUE")]
        [Required]
        public decimal DiscountValue { get; set; }

        [ForeignKey(nameof(CustId))]

        [InverseProperty(nameof(Cust.Cust_CustDiscount))]
        public virtual Cust CustDiscount_Cust { get; set; }

    }
}
