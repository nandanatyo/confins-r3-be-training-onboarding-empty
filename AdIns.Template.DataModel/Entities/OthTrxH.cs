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
    [Table("OTH_TRX_H")]
    public class OthTrxH : BaseEntity
    {
        public OthTrxH()
        {
            this.OthTrxH_OthTrxDs = new HashSet<OthTrxD>();
        }

        [Column("OTH_TRX_H_ID")]
        [Key]
        public long OthTrxHId { get; set; }

        [Column("OTH_TRX_H_NO")]
        [StringLength(20)]
        public string OthTrxHNo { get; set; }

        [Column("POST_DT")]
        [Required]
        public DateTime PostDt { get; set; }

        [Column("VALUE_DT")]
        [Required]
        public DateTime ValueDt { get; set; }

        [Column("OTH_TRX_TYPE_CODE")]
        [StringLength(20)]
        public string OthTrxTypeCode { get; set; }

        [Column("OFFICE_BANK_ACC_ID")]
        [Required]
        public long OfficeBankAccId { get; set; }

        [Column("REF_NO")]
        [StringLength(20)]
        public string RefNo { get; set; }

        [Column("REF_CURR_ID")]
        [Required]
        public long RefCurrId { get; set; }

        [Column("OTH_TRX_AMT", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal OthTrxAmt { get; set; }

        [Column("REF_WOP_CODE")]
        [StringLength(20)]
        public string RefWopCode { get; set; }

        [Column("NOTES")]
        [AllowNull]
        [StringLength(50)]
        public string? Notes { get; set; }

        [Column("JOURNAL_NO")]
        [AllowNull]
        [StringLength(20)]
        public string? JournalNo { get; set; }

        [InverseProperty(nameof(OthTrxD.OthTrxD_OthTrxH))]
        public virtual ICollection<OthTrxD> OthTrxH_OthTrxDs { get; set; }

        [InverseProperty(nameof(OfficeBankAcc.OfficeBankAcc_OthTrxHs))]
        [ForeignKey(nameof(OfficeBankAccId))]
        public virtual OfficeBankAcc OthTrxH_OfficeBankAcc { get; set; }

        [InverseProperty(nameof(RefCurr.RefCurr_OthTrxHs))]
        [ForeignKey(nameof(RefCurrId))]
        public virtual OfficeBankAcc OthTrxH_RefCurr { get; set; }
    }
}
