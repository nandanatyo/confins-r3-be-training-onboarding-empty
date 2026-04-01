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
    [Table("REF_BANK")]
    public class RefBank : BaseEntity
    {
        public RefBank()
        {
            this.RefBank_OfficeBankAccs = new HashSet<OfficeBankAcc>();
        }

        [Column("REF_BANK_ID")]
        [Key]
        public long RefBankId { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(100)]
        public string BankName { get; set; }

        [InverseProperty(nameof(OfficeBankAcc.OfficeBankAcc_RefBank))]
        public virtual ICollection<OfficeBankAcc> RefBank_OfficeBankAccs { get; set; }
    }
}
