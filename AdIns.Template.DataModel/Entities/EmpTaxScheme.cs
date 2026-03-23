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
        // Relationship

        // Entity
        [Key]
        [Column("EMP_TAX_SCHEME_ID")]
        public long EmpTaxSchemeId { get; set; }


        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]


        [Column("EMP_ITEM_KEY")]
        [Required, StringLength(20)]
        public string EmpItemKey { get; set; }


        [Column("REF_TAX_SCHEME_ID")]
        [Required]
        public long RefTaxSchemeId { get; set; }
        [ForeignKey(nameof(RefTaxSchemeId))]


        // Inverse Property
        // many end
        [InverseProperty(nameof(Employee.EmpTaxSchemes))]
        public virtual Employee Employees { get; set; }


        [InverseProperty(nameof(RefTaxScheme.EmpTaxSchemes))]
        public virtual RefTaxScheme RefTaxSchemes { get; set; }
    }
}
