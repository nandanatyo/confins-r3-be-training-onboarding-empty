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
        //Constructor 1 to many | EMP_TAX_SCHEME
        public RefTaxScheme() {
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }
        //Entity
        [Key]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }

        [Column("CONTRACT_STATUS")]
        [StringLength(15)]
        [Required]
        public string ContractStatus { get; set; }

        [Column("ITEM_DESC")]
        [StringLength(100)]
        [Required]
        public string ItemDesc { get; set; }

        [Column("ITEM_KEY")]
        [StringLength(20)]
        [Required]
        public string ItemKey { get; set; }

        //InverseProperty
        [InverseProperty(nameof(EmpTaxScheme.RefTaxSchemes))]
        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }
    }
}
