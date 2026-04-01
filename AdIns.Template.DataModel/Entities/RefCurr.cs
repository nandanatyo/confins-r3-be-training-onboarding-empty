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
    [Table("REF_CURR")]
    public class RefCurr : BaseEntity
    {
        public RefCurr()
        {
            this.RefCurr_OfficeBankAccs = new HashSet<OfficeBankAcc>();
            this.RefCurr_OthTrxHs = new HashSet<OthTrxH>();
        }

        [Column("REF_CURR_ID")]
        [Key]
        public long RefCurrId { get; set; }

        [Column("CURR_NAME")]
        [Required]
        [StringLength(100)]
        public string CurrName { get; set; }

        [Column("CURR_CODE")]
        [Required]
        [StringLength(5)]
        public string CurrCode { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        [StringLength(1)]
        public char IsActive { get; set; }

        [InverseProperty(nameof(OfficeBankAcc.OfficeBankAcc_RefCurr))]
        public virtual ICollection<OfficeBankAcc> RefCurr_OfficeBankAccs { get; set; }

        [InverseProperty(nameof(OthTrxH.OthTrxH_RefCurr))]
        public virtual ICollection<OthTrxH> RefCurr_OthTrxHs { get; set; }
    }
}
