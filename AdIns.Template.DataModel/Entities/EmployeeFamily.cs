using AdIns.DataModel;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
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
    public partial class EmployeeFamily : BaseEntity
    {
        // Relationship

        // Entity
        [Key]
        [Column("EMPLOYEE_FAMILY_ID")]
        public long EmployeeFamilyId { get; set; }


        [Column("FAMILY_NAME")]
        [Required, StringLength(100)]
        public string FamilyName { get; set; }


        [Column("REF_FAMILY_RELATION_ID")]
        [Required]
        public long RefFamilyRelationId { get; set; }
        [ForeignKey(nameof(RefFamilyRelationId))]


        [Column("EMPLOYEE_ID")]
        [Required]
        public long EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]


        [Column("FAMILY_ADDRESS")]
        [Required, StringLength(200)]
        public string FamilyAddress { get; set; }


        [Column("FAMILY_PHONE_NUMBER")]
        [Required, StringLength(15)]
        public string FamilyPhoneNumber { get; set; }


        // Inverse Property
        // many end
        [InverseProperty(nameof(RefFamilyRelation.EmployeeFamilies))]
        public virtual RefFamilyRelation RefFamilyRelations { get; set; }


        [InverseProperty(nameof(Employee.EmployeeFamilies))]
        public virtual Employee Employees { get; set; }
    }
}
