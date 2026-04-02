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
    [Table("OTH_TRX_H")]
    public partial class OthTrxH : BaseEntity
    {
        //Relationship
        public OthTrxH() 
        {
            OthTrxDs = new HashSet<OthTrxD>();
        }

        //Entity
        [Key]
        [Column("OTH_TRX_H_ID")]
        public long OthTrxHId { get; set; }

        [Column("OTH_TRX_H_NO")]
        [Required]
        [StringLength(20)]
        public string OthTrxHNo { get; set; }

        [Column("POST_DATE")]
        [Required]
        public DateTime PostDate { get; set; }

        [Column("VALUE_DATE")]
        [Required]
        public DateTime ValueDate { get; set; }

        [Column("OTH_TRX_TYPE_CODE")]
        [Required]
        [StringLength(20)]
        public string OthTrxTypeCode { get; set; }

        [Column("OFFICE_BANK_ACC_ID")]
        public long OfficeBankAccId { get; set; }

        [Column("REF_NO")]
        [Required]
        [StringLength(20)]
        public string RefNo { get; set; }

        [Column("REF_CURR_ID")]
        public long RefCurrId { get; set; }

        [Column("OTH_TRX_AMT", TypeName = "decimal (17,2)")]
        [Required]
        public decimal OthTrxAmt { get; set; }

        [Column("REF_WOP_CODE")]
        [Required]
        [StringLength(20)]
        public string RefWopCode { get; set; }

        [Column("NOTES")]
        [StringLength(50)]
        public string? Notes { get; set; }

        [Column("JOURNAL_NO")]
        [Required]
        [StringLength(50)]
        public string? JournalNo { get; set; }

        //Inverse Property
        [InverseProperty(nameof(OthTrxD.OthTrxHs))]
        public virtual ICollection<OthTrxD> OthTrxDs { get; set; }

        [ForeignKey(nameof(OfficeBankAccId))]
        [InverseProperty(nameof(OfficeBankAcc.OthTrxHs))]
        public virtual OfficeBankAcc OfficeBankAccs { get; set; }

        [ForeignKey(nameof(RefCurrId))]
        [InverseProperty(nameof(RefCurr.OthTrxHs))]
        public virtual RefCurr RefCurrs { get; set; }
    }
}
