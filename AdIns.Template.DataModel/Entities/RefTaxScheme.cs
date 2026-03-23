using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_TAX_SCHEME")]
    public class RefTaxScheme : BaseEntity
    {
        //1-m emp_tax_scheme x

        public RefTaxScheme()
        {
            this.RefTaxScheme_EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }

        [Column("REF_TAX_SCHEME_ID")]
        [Key]
        public long RefTaxSchemeId { get; set; }

        [Column("CONTRACT_STATUS")]
        [AllowNull]
        [StringLength(15)]
        public string? ContractStatus { get; set; }

        [Column("ITEM_DESC")]
        [Required]
        [StringLength(100)]
        public string ItemDesc { get; set; }

        [Column("ITEM_KEY")]
        [Required]
        [StringLength(20)]
        public string ItemKey { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.EmpTaxScheme_RefTaxScheme))]
        public virtual ICollection<EmpTaxScheme> RefTaxScheme_EmpTaxSchemes { get; set; }
    }
}
