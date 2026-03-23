using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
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

        [InverseProperty(nameof(EmpTaxScheme.EmpTaxScheme_RefTaxScheme))]
        public virtual ICollection<EmpTaxScheme> RefTaxScheme_EmpTaxScheme { get; set; }

        [AllowNull]
        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        public string? ContractStatus { get; set; }

        [Required]
        [Column("ITEM_DESC")]
        [StringLength(100)]
        public string ItemDesc { get; set; }

        [Required]
        [Column("ITEM_KEY")]
        [StringLength(20)]
        public string ItemKey { get; set; }
    }
}
