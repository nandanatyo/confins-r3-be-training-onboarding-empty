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
        //Tidak ada constructor

        //Entity
        [Key]
        [Column("EMP_TAX_SCHEME_ID")]
        public long EmpTaxSchemeId { get; set; }

        //Foreign Key EMPLOYEE
        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }

        [Column("EMP_ITEM_KEY")]
        [StringLength(20)]
        [Required]
        public string EmpItemKey { get; set; }

        //Foreign Key REF_TAX_SCHEME
        [Column("REF_TAX_SCHEME_ID")]
        [Required]
        public long RefTaxSchemeId { get; set; }


        //Inverse property
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.EmpTaxSchemes))]
        public virtual Employee Employees { get; set; }

        [ForeignKey(nameof(RefTaxSchemeId))]
        [InverseProperty(nameof(RefTaxScheme.EmpTaxSchemes))]
        public virtual RefTaxScheme RefTaxSchemes { get; set; }
    }
}
