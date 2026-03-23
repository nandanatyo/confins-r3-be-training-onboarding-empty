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

        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }

        [Column("EMP_ITEM_KEY")]
        [Required]
        [StringLength(20)]
        public string EmpItemKey { get; set; }

        [Column("REF_TAX_SCHEME_ID")]
        [Required]
        public long RefTaxSchemeId { get; set; }

        // Inverse Property
        // EmpTaxScheme to Employee (N - 1)
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.Employee_EmpTaxScheme))]
        public virtual Employee EmpTaxScheme_Employee { get; set; }

        // EmpTaxScheme to RefTaxScheme (N - 1)
        [ForeignKey(nameof(RefTaxSchemeId))]
        [InverseProperty(nameof(RefTaxScheme.RefTaxScheme_EmpTaxScheme))]
        public virtual RefTaxScheme EmpTaxScheme_RefTaxScheme { get; set; }
    }
}
