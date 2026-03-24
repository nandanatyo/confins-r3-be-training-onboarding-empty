using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel
{
    [Table("REF_TAX_SCHEME")]
    public partial class RefTaxScheme : BaseEntity
    {
        public RefTaxScheme()
        {
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }

        [Key]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }

        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        public string ContractStatus { get; set; }

        [Required]
        [Column("ITEM_DESC")]
        [StringLength(100)]
        public string ItemDesc { get; set; }

        [Required]
        [Column("ITEM_KEY")]
        [StringLength(20)]
        public string ItemKey { get; set; }

        [InverseProperty(nameof(EmpTaxScheme.RefTaxSchemes))]
        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }
    }
}