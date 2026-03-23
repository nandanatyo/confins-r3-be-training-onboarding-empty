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

        [Required]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.Employee_EmpTaxScheme))]
        public virtual Employee EmpTaxScheme_Employee { get; set; }

        [Required]
        [Column("EMP_ITEM_KEY")]
        [StringLength(20)]
        public string EmpItemKey { get; set; }

        [Required]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }
        [ForeignKey(nameof(RefTaxSchemeId))]
        [InverseProperty(nameof(RefTaxScheme.RefTaxScheme_EmpTaxScheme))]
        public virtual RefTaxScheme EmpTaxScheme_RefTaxScheme { get; set; }

    }
}
