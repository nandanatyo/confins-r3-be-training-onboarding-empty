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
    [Table("EMP_TAX_SCHEME")]
    public partial class EmpTaxScheme : BaseEntity
    {
        [Key]
        [Column("EMP_TAX_SCHEME_ID")]
        public long EmpTaxSchemeId { get; set; }

        [Column("EMP_ITEM_KEY")]
        [Required]
        [StringLength(20)]
        public string EmpItemKey { get; set; }

        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }

        [Column("REF_TAX_SCHEME_ID")]
        [Required]
        public long RefTaxSchemeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Entities.Employee.EmpTaxSchemes))]
        public virtual Employee Employee { get; set; }

        [ForeignKey(nameof(RefTaxSchemeId))]
        [InverseProperty(nameof(Entities.RefTaxScheme.EmpTaxSchemes))]
        public virtual RefTaxScheme RefTaxScheme { get; set; }
    }
}
