using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_FAMILY_RELATION")]
    public partial class RefFamilyRelation: BaseEntity
    {
        // Relationship
        public RefFamilyRelation()
        {
            RefFamilyRelation_EmployeeFamily = new HashSet<EmployeeFamily>();
        }
        // Entity
        [Key]
        [Column("REF_FAMILY_RELATION_ID")]
        public long RefFamilyRelationId { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [Column("FAMILY_RELATION_NAME")]
        [Required]
        [StringLength(100)]
        public string FamilyRelationName { get; set; }

        // Inverse Property
        [InverseProperty(nameof(EmployeeFamily.EmployeeFamily_RefFamilyRelation))]
        public virtual ICollection<EmployeeFamily> RefFamilyRelation_EmployeeFamily { get; set; }
    }
}
