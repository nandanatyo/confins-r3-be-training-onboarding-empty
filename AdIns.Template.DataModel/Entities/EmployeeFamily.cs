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
    [Table("EMPLOYEE_FAMILY")]
    public partial class EmployeeFamily: BaseEntity
    {
        [Key]
        [Column("EMPLOYEE_FAMILY_ID")]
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

        [Column("FAMILY_ADRESS")]
        [Required]
        [StringLength(200)]
        public string FamilyAdress { get; set; }

        [Column("FAMILY_PHONE_NUMBER")]
        [Required]
        [StringLength(15)]
        public string FamilyPhoneNumber { get; set; }

        // Inverse relationship EmployeeFamily - Employee
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.EmployeeFamilies))]
        public virtual Employee Employees { get; set; }

        // Inverse relationship RefFamilyRelation - EmployeeFamily
        [ForeignKey(nameof(RefFamilyRelationId))]
        [InverseProperty(nameof(RefFamilyRelation.EmployeeFamilies))]
        public virtual RefFamilyRelation RefFamilyRelations { get; set; }
    }
}