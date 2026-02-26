

using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_BANK")]
    public partial class  RefBank : BaseEntity
    {
        [Key]
        [Column("REF_BANK_ID")]
        public long RefBankId { get; set; }


        [Required]
        [Column("BANK_NAME")]
        [StringLength(100)]
        public string BankName { get; set; }

        [Required]
        [Column("BANK_BRANCH")]
        [StringLength(50)]
        public string BankBranch { get; set; }
    }
}
