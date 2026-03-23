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
    [Table("EMPLOYEE_FAMILY")]
    public class EmployeeFamily : BaseEntity
    {
        //m-1 ref_family_relation x
        //m-1 employee x

        [Column("EMPLOYEE_FAMILY_ID")]
        [Key]
        public long EmployeeFamilyId { get; set; }

        [Column("FAMILY_NAME")]
        [Required]
        [StringLength(100)]
        public string FamilyName { get; set; }

        [Column("REF_FAMILY_RELATION_ID")]
        [Required]
        public long RefFamilyRelationId { get; set; }

        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }

        [Column("FAMILY_ADDRESS")]
        [Required]
        [StringLength(200)]
        public string FamilyAddress { get; set; }

        [Column("FAMILY_PHONE_NUMBER")]
        [Required]
        [StringLength(15)]
        public string FamilyPhoneNumber { get; set; }

        [InverseProperty(nameof(RefFamilyRelation.RefFamilyRelation_EmployeeFamilies))]
        [ForeignKey(nameof(RefFamilyRelationId))]
        public virtual RefFamilyRelation EmployeeFamily_RefFamilyRelation { get; set; }

        [InverseProperty(nameof(Employee.Employee_EmployeeFamilies))]
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee EmployeeFamily_Employee { get; set; }
    }
}
