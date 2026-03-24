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
    public class EmployeeFamily : BaseEntity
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

        [Required, StringLength(100)]
        [Column("FAMILY_NAME")]
        public string FamilyName { get; set; }

        [Required, StringLength(200)]
        [Column("FAMILY_ADDRESS")]
        public string FamilyAddress { get; set; }

        [Required, StringLength(15)]
        [Column("FAMILY_PHONE_NUMBER")]
        public string FamilyPhoneNumber { get; set; }

        // 🔗
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee Employee { get; set; }

        [ForeignKey(nameof(RefFamilyRelationId))]
        public virtual RefFamilyRelation RefFamilyRelation { get; set; }
    }
}
