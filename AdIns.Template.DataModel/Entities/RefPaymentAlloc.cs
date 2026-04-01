using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_PAYMENT_ALLOC")]
    public class RefPaymentAlloc : BaseEntity
    {
        public RefPaymentAlloc()
        {
            this.RefPaymentAlloc_OthTrxDs = new HashSet<OthTrxD>();
        }

        [Column("REF_PAYMENT_ALLOC_ID")]
        [Key]
        public long RefPaymentAllocId { get; set; }

        [Column("PAYMENT_ALLOC_CODE")]
        [StringLength(20)]
        public string PaymentAllocCode { get; set; }

        [Column("PAYMENT_ALLOCATION_NAME")]
        [StringLength(100)]
        public string PaymentAllocationName { get; set; }

        [Column("IS_ACTIVE")]
        [StringLength(1)]
        public char IsActive { get; set; }

        [Column("BASE_COA")]
        [AllowNull]
        [StringLength(50)]
        public string? BaseCoa { get; set; }

        [Column("IS_PAYMENT_RECEIVE")]
        [StringLength(1)]
        public char IsPaymentReceive { get; set; }

        [Column("IS_PETTY_CASH")]
        [StringLength(1)]
        public char IsPettyCash { get; set; }

        [InverseProperty(nameof(OthTrxD.OthTrxD_RefPaymentAlloc))]
        public virtual ICollection<OthTrxD> RefPaymentAlloc_OthTrxDs { get; set; }
    }
}
