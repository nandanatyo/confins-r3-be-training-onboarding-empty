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
    public class RefFamilyRelation : BaseEntity
    {
        public RefFamilyRelation()
        {
            EmployeeFamilies = new HashSet<EmployeeFamily>();
        }

        [Key]
        [Column("REF_FAMILY_RELATION_ID")]
        public long RefFamilyRelationId { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [Required, StringLength(100)]
        [Column("FAMILY_RELATION_NAME")]
        public string FamilyRelationName { get; set; }

        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; }
    }
}
