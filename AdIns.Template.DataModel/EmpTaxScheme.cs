using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel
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

        [Required]
        [Column("EMP_ITEM_KEY")]
        [StringLength(20)]
        public string EmpItemKey { get; set; }

        [Required]
        [Column("REF_TAX_SCHEME_ID")]
        public long RefTaxSchemeId { get; set; }

        // Relationship
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.EmployeeTaxSchemes))]
        public virtual Employee Employees { get; set; }

        [ForeignKey(nameof(RefTaxSchemeId))]
        [InverseProperty(nameof(RefTaxScheme.EmpTaxSchemes))]
        public virtual RefTaxScheme RefTaxSchemes { get; set; }
    }
}