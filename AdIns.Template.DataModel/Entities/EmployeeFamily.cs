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
    public partial class EmployeeFamily : BaseEntity
    {
        //Gaada constructor

        //Entity
        [Key]
        [Column("EMPLOYEE_FAMILY_ID")]
        public long EmployeeFamilyId { get; set; }

        [Column("FAMILY_NAME")]
        [StringLength(100)]
        [Required]
        public string FamilyName { get; set; }

        //Foreign Key REF_FAMILY_RELATION
        [Column("REF_FAMILY_RELATION_ID")]
        [Required]
        public long RefFamilyRelationId { get; set; }

        //Foreign Key EMPLOYEE
        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }

        [Column("FAMILY_ADDRESS")]
        [StringLength(200)]
        [Required]
        public string FamilyAddress { get; set; }

        [Column("FAMILY_PHONE_NUMBER")]
        [StringLength(15)]
        [Required]
        public string FamilyPhoneNumber { get; set; }

        //InverseProperty

        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.EmployeeFamilys))]
        public virtual Employee Employees { get; set; }

        [ForeignKey(nameof(RefFamilyRelationId))]
        [InverseProperty(nameof(RefFamilyRelation.EmployeeFamilys))]
        public virtual RefFamilyRelation RefFamilyRelations { get; set; }
    }
}
