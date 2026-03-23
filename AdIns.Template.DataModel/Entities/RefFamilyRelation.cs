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
    [Table("REF_FAMILY_RELATION")]
    public partial class RefFamilyRelation : BaseEntity
    {
        //constructor 1 to many | EMPLOYEE_FAMILY
        public RefFamilyRelation() {
            EmployeeFamilys = new HashSet<EmployeeFamily>();
        }
        //eNTITY
        [Key]
        [Column("REF_FAMILY_RELATION_ID")]
        public long RefFamilyRelationId { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [Column("FAMILY_RELATION_NAME")]
        [StringLength(100)]
        [Required]
        public string FamilyRelationName { get; set; }

        //InverseProperty
        [InverseProperty(nameof(EmployeeFamily.RefFamilyRelations))]
        public virtual ICollection<EmployeeFamily> EmployeeFamilys { get; set; }
    }
}
