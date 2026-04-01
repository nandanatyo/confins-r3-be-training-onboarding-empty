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
    [Table("OTH_TRX_D")]
    public class OthTrxD : BaseEntity
    {
        [Column("OTH_TRX_D_ID")]
        [Key]
        public long OthTrxDId { get; set; }

        [Column("OTH_TRX_H_ID")]
        [Required]
        public long OthTrxHId { get; set; }

        [Column("REF_PAYMENT_ALLOC_ID")]
        [Required]
        public long RefPaymentAllocId { get; set; }

        [Column("TRX_DESCR")]
        [AllowNull]
        [StringLength(200)]
        public string? TrxDescr { get; set; }

        [Column("TRX_AMT", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal TrxAmt { get; set; }

        [Column("REF_OFFICE_ID")]
        [Required]
        public long RefOfficeId { get; set; }

        [InverseProperty(nameof(OthTrxH.OthTrxH_OthTrxDs))]
        [ForeignKey(nameof(OthTrxHId))]
        public virtual OthTrxH OthTrxD_OthTrxH { get; set; }

        [InverseProperty(nameof(RefPaymentAlloc.RefPaymentAlloc_OthTrxDs))]
        [ForeignKey(nameof(RefPaymentAllocId))]
        public virtual RefPaymentAlloc OthTrxD_RefPaymentAlloc { get; set; }

        [InverseProperty(nameof(RefOffice.RefOffice_OthTrxDs))]
        [ForeignKey(nameof(RefOfficeId))]
        public virtual RefOffice OthTrxD_RefOffice { get; set; }
    }
}
