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
    // Nama table
    [Table("REF_FAMILY_RELATION")]
    public partial class RefFamilyRelation : BaseEntity
    {
        public RefFamilyRelation()
        {
            RefFamilyRelation_EmployeeFamily = new HashSet<EmployeeFamily>();
        }

        [Key] // Primary Key
        [Column("REF_FAMILY_RELATION_ID")] // Nama kolom
        public long RefFamilyRelationId { get; set; }

        [InverseProperty(nameof(EmployeeFamily.EmployeeFamily_RefFamilyRelation))]
        public virtual ICollection<EmployeeFamily> RefFamilyRelation_EmployeeFamily { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [Required]
        [Column("FAMILY_RELATION_NAME")]
        [StringLength(100)]
        public string FamilyRelationName { get; set; }
    }
}
