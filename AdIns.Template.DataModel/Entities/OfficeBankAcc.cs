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
    [Table("OFFICE_BANK_ACC")]
    public class OfficeBankAcc : BaseEntity
    {
        public OfficeBankAcc()
        {
            this.OfficeBankAcc_OthTrxHs = new HashSet<OthTrxH>();
        }

        [Column("OFFICE_BANK_ACC_ID")]
        [Key]
        public long OfficeBankAccId { get; set; }

        [Column("REF_OFFICE_ID")]
        [Required]
        public long RefOfficeId { get; set; }

        [Column("OFFICE_BANK_ACC_CODE")]
        [AllowNull]
        [StringLength(20)]
        public string? OfficeBankAccCode { get; set; }

        [Column("OFFICE_BANK_ACC_BRANCH")]
        [AllowNull]
        [StringLength(100)]
        public string? OfficeBankAccBranch { get; set; }

        [Column("OFFICE_BANK_ACC_NAME")]
        [AllowNull]
        [StringLength(100)]
        public string? OfficeBankAccName { get; set; }

        [Column("OFFICE_BANK_ACC_NO")]
        [AllowNull]
        [StringLength(50)]
        public string? OfficeBankAccNo { get; set; }

        [Column("REF_BANK_ID")]
        [Required]
        public long RefBankId { get; set; }

        [Column("REF_CURR_ID")]
        [Required]
        public long RefCurrId { get; set; }

        [Column("MR_BANK_ACC_PURPOSE")]
        [Required]
        [StringLength(20)]
        public string MrBankAccPurpose { get; set; }

        [Column("END_BAL_AMT", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal EndBalAmt { get; set; }

        [Column("BANK_ACC_TYPE")]
        [Required]
        [StringLength(20)]
        public string BankAccType { get; set; }

        [InverseProperty(nameof(OthTrxH.OthTrxH_OfficeBankAcc))]
        public virtual ICollection<OthTrxH> OfficeBankAcc_OthTrxHs { get; set; }

        [InverseProperty(nameof(RefOffice.RefOffice_OfficeBankAccs))]
        [ForeignKey(nameof(RefOfficeId))]
        public virtual RefOffice OfficeBankAcc_RefOffice { get; set; }

        [InverseProperty(nameof(RefBank.RefBank_OfficeBankAccs))]
        [ForeignKey(nameof(RefBankId))]
        public virtual RefBank OfficeBankAcc_RefBank { get; set; }

        [InverseProperty(nameof(RefCurr.RefCurr_OfficeBankAccs))]
        [ForeignKey(nameof(RefCurrId))]
        public virtual RefCurr OfficeBankAcc_RefCurr { get; set; }
    }
}
