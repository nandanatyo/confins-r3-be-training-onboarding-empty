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
        //Relationship 1 to many ke Emp Tax Scheme
        public RefTaxScheme()
        {
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }

        //Entity
        [Key]
        [Column("REF_TAX_SCHEME_ID")]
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

        //Inverse Prop
        [InverseProperty(nameof(EmpTaxScheme.RefTaxSchemes))]
        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }

    }
}
