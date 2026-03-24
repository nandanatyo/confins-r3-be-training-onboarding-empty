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
    public class RefTaxScheme : BaseEntity
    {
        public RefTaxScheme()
        {
            EmpTaxSchemes = new HashSet<EmpTaxScheme>();
        }

        [Key]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }

        [Required, StringLength(15)]
        [Column("CONTRACT_STATUS")]
        public string ContractStatus { get; set; }

        [Required, StringLength(100)]
        [Column("ITEM_DESC")]
        public string ItemDesc { get; set; }

        [Required, StringLength(20)]
        [Column("ITEM_KEY")]
        public string ItemKey { get; set; }

        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; }
    }
}
