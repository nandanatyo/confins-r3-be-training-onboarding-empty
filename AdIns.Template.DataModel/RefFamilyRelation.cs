using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel
{
    [Table("REF_FAMILY_RELATION")]
    public partial class RefFamilyRelation : BaseEntity
    {
        public RefFamilyRelation()
        {
            EmployeeFamilies = new HashSet<EmployeeFamily>();
        }

        [Key]
        [Column("REF_FAMILY_RELATION_ID")]
        public long RefFamilyRelationId { get; set; }

        [Required]
        [Column("FAMILY_RELATION_NAME")]
        [StringLength(100)]
        public string FamilyRelationName { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(EmployeeFamily.RefFamilyRelations))]
        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; }
    }
}