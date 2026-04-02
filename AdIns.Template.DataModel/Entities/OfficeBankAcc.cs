using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    //Table Name
    [Table("OFFICE_BANK_ACC")]
    public partial class OfficeBankAcc : BaseEntity
    {
        //Relationship
        public OfficeBankAcc() 
        {
            OthTrxHs = new HashSet<OthTrxH>();
        }

        //Entity
        [Key]
        [Column("OFFICE_BANK_ACC_ID")]
        public long OfficeBankAccId { get; set; }

        [Column("REF_OFFICE_ID")]
        [Required]
        public long RefOfficeId { get; set; }

        [Column("OFFICE_BANK_ACC_CODE")]
        [StringLength(20)]
        public string? OfficeBankAccCode { get; set; }

        [Column("OFFICE_BANK_ACC_BRANCH")]
        [StringLength(100)]
        public string? OfficeBankAccBranch { get; set; }

        [Column("OFFICE_BANK_ACC_NAME")]
        [StringLength(100)]
        public string? OfficeBankAccName { get; set; }

        [Column("OFFICE_BANK_ACC_NO")]
        [StringLength(50)]
        public string? OfficeBankAccNo { get; set; }

        [Column("REF_BANK_ID")]
        public long RefBankId { get; set; }

        [Column("REF_CURR_ID")]
        public long RefCurrId { get; set; }

        [Column("MR_BANK_ACC_PURPOSE")]
        [Required]
        [StringLength(20)]
        public string MrBankAccPurpose { get; set; }

        [Column("END_BAL_AMT", TypeName = "decimal (17,2)")]
        [Required]
        public decimal EndBalAmt { get; set; }

        [Column("BANK_ACC_TYPE")]
        [Required]
        [StringLength(20)]
        public string BankAccType { get; set; }

        //Inverse Property
        [ForeignKey(nameof(RefBankId))]
        [InverseProperty(nameof(RefBank.OfficeBankAccs))]
        public virtual RefBank RefBanks { get; set; }

        [ForeignKey(nameof(RefOfficeId))]
        [InverseProperty(nameof (RefOffice.OfficeBankAccs))]
        public virtual RefOffice RefOffices { get; set; }

        [ForeignKey(nameof(RefCurrId))]
        [InverseProperty(nameof(RefCurr.OfficeBankAccs))]
        public virtual RefCurr RefCurrs { get; set; }

        [InverseProperty(nameof(OthTrxH.OfficeBankAccs))]
        public virtual ICollection<OthTrxH> OthTrxHs { get; set; }
    }
}
