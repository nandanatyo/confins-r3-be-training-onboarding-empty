using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel
{
    [Table("EMPLOYEE_FAMILY")]
    public partial class EmployeeFamily : BaseEntity
    {
        [Key]
        [Column("EMPLOYEE_FAMILY_ID")]
        public long EmployeeFamilyId { get; set; }

        [Required]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }

        [Required]
        [Column("REF_FAMILY_RELATION_ID")]
        public long RefFamilyRelationId { get; set; }

        [Required]
        [Column("FAMILY_NAME")]
        [StringLength(100)]
        public string FamilyName { get; set; }

        [Required]
        [Column("FAMILY_ADDRESS")]
        [StringLength(200)]
        public string FamilyAddress { get; set; }

        [Required]
        [Column("FAMILY_PHONE_NUMBER")]
        [StringLength(15)]
        public string FamilyPhoneNumber { get; set; }

        // Relationship
        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.EmployeeFamilies))]
        public virtual Employee Employees { get; set; }

        [ForeignKey(nameof(RefFamilyRelationId))]
        [InverseProperty(nameof(RefFamilyRelation.EmployeeFamilies))]
        public virtual RefFamilyRelation RefFamilyRelations { get; set; }
    }
}