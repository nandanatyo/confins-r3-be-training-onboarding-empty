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
        [Column("FAMILY_NAME")]
        [StringLength(100)]
        public string FamilyName { get; set; }

        [Required]
        [Column("REF_FAMILY_RELATION_ID")]
        public long RefFamilyRelationId { get; set; }

        [Required]
        [Column("EMPLOYEE_ID")]
        public long EmployeeId { get; set; }

        [Required]
        [Column("FAMILY_ADDRESS")]
        [StringLength(200)]
        public string FamilyAddress { get; set; }

        [Required]
        [Column("FAMILY_PHONE_NUMBER")]
        [StringLength(15)]
        public string FamilyPhoneNumber { get; set; }

        [ForeignKey(nameof(RefFamilyRelationId))]
        public virtual RefFamilyRelation RefFamilyRelation { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee Employee { get; set; }
    }
}
