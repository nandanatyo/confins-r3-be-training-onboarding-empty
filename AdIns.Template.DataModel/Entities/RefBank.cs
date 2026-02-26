using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_BANK")]
    public partial class RefBank : BaseEntity
    {
        [Column("REF_BANK_ID")]
        [Key]
        public long RefBankId { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(100)]
        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(50)]
        public string BankBranch { get; set; }
    }
}
