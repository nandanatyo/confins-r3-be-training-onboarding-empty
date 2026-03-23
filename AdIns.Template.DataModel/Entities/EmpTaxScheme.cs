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
    [Table("EMP_TAX_SCHEME")]
    public class EmpTaxScheme : BaseEntity
    {
        //m-1 employee x
        //m-1 ref_tax_scheme x

        [Column("EMP_TAX_SCHEME_ID")]
        [Key]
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

        [InverseProperty(nameof(Employee.Employee_EmpTaxSchemes))]
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee EmpTaxScheme_Employee { get; set; }

        [InverseProperty(nameof(RefTaxScheme.RefTaxScheme_EmpTaxSchemes))]
        [ForeignKey(nameof(RefTaxSchemeId))]
        public virtual RefTaxScheme EmpTaxScheme_RefTaxScheme { get; set; }
    }
}
