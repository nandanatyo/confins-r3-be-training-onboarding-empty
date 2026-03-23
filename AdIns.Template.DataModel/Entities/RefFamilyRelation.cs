using AdIns.DataModel;
using NPOI.POIFS.Properties;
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
        //Relationship 1 to many ke Employee Family
        public RefFamilyRelation() 
        {
            EmployeeFamilies = new HashSet<EmployeeFamily>();
        }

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


        //[InverseProperty(nameof(EmployeeFamily.RefFamilyRelations))]
        //public virtual EmployeeFamily EmployeeFamilies { get; set; }



        [InverseProperty(nameof(EmployeeFamily.RefFamilyRelations))]
        public virtual ICollection<EmployeeFamily> EmployeeFamilies { get; set; }
    }
}
