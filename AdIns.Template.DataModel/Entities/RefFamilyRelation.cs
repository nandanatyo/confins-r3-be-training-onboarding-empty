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
    [Table("REF_FAMILY_RELATION")]
    public class RefFamilyRelation : BaseEntity
    {
        //1-m employee_family x

        public RefFamilyRelation()
        {
            this.RefFamilyRelation_EmployeeFamilies = new HashSet<EmployeeFamily>();
        }

        [Column("REF_FAMILY_RELATION_ID")]
        [Key]
        public long RefFamilyRelationId { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [Column("FAMILY_RELATION_NAME")]
        [Required]
        [StringLength(100)]
        public string FamilyRelationName { get; set; }

        [InverseProperty(nameof(EmployeeFamily.EmployeeFamily_RefFamilyRelation))]
        public virtual ICollection<EmployeeFamily> RefFamilyRelation_EmployeeFamilies { get; set; }
    }
}
