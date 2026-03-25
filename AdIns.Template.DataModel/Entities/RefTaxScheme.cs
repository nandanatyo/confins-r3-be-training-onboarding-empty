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
        [Key]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }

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

        public virtual ICollection<EmpTaxScheme> EmpTaxSchemes { get; set; } = new List<EmpTaxScheme>();
    }
}
