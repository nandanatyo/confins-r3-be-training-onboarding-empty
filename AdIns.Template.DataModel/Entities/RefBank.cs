using AdIns.DataModel;
using Castle.Core.Resource;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_BANK")]
    public partial class RefBank : BaseEntity
    {
        // relationship
        

        // entity
        [Key]
        [Column("REF_BANK_ID")]

        public long RefBankId { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(100)]

        public string BankName { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(20)]

        public string BankBranch { get; set; }



    }
}
