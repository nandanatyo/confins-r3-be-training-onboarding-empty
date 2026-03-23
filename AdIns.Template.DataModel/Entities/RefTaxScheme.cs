using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_TAX_SCHEME")]
    public partial class RefTaxScheme : BaseEntity
    {
        public RefTaxScheme()
        {
            RefTaxScheme_EmpTaxScheme = new HashSet<EmpTaxScheme>();
        }

        [Key]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }

        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        public string ContractStatus { get; set; }

        [Column("ITEM_DESC")]
        [Required]
        [StringLength(100)]
        public string ItemDesc { get; set; }

        [Column("ITEM_KEY")]
        [Required]
        [StringLength(20)]
        public string ItemKey { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.EmpTaxScheme_RefTaxScheme))]
        public virtual ICollection<EmpTaxScheme> RefTaxScheme_EmpTaxScheme { get; set; }
    }
}
