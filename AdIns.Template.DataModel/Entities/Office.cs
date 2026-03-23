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
    [Table("OFFICE")]
    public partial class Office: BaseEntity
    {
        // Relationship
        public Office()
        {
            Office_Employee = new HashSet<Employee>();
            ChildOffice = new HashSet<Office>();
        }
        // Entity
        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

        [Column("OFFICE_CODE")]
        [Required]
        [StringLength(13)]
        public string OfficeCode { get; set; }

        [Column("OFFICE_NAME")]
        [Required]
        [StringLength(100)]
        public string OfficeName { get; set; }

        [Column("MAIN_BRANCH")]
        [Required]
        public bool MainBranch { get; set; }

        [Column("OFFICE_PARENT_ID")]
        [Required]
        public long OfficeParentId { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [Column("OFFICE_ADDRESS")]
        [Required]
        [StringLength(200)]
        public string OfficeAddress { get; set; }

        [Column("OFFICE_PHONE_NUMBER")]
        [Required]
        [StringLength(15)]
        public string OfficePhoneNumber { get; set; }

        [Column("REF_ZIP_CODE_ID")]
        [Required]
        public long RefZipcodeId { get; set; }

        // Inverse Property
        [InverseProperty(nameof(Employee.Employee_Office))]
        public virtual ICollection<Employee> Office_Employee { get; set; }

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(ChildOffice))]
        public virtual Office ParentOffice { get; set; }

        [InverseProperty(nameof(ParentOffice))]
        public virtual ICollection<Office> ChildOffice { get; set; }

        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.RefZipcode_Office))]
        public virtual RefZipcode Office_RefZipcode { get; set; }
    }
}
