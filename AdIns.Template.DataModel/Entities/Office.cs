using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("OFFICE")]
    public partial class Office : BaseEntity
    {
        public Office()
        {
            Office_Employee = new HashSet<Employee>();
            ChildOffice = new HashSet<Office>();
        }

        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }
        [InverseProperty(nameof(Employee.Employee_Office))]
        public virtual ICollection<Employee> Office_Employee { get; set; }

        [Required]
        [Column("OFFICE_CODE")]
        [StringLength(13)]
        public string OfficeCode { get; set; }

        [Required]
        [Column("OFFICE_NAME")]
        [StringLength(100)]
        public string OfficeName { get; set; }

        [Required]
        [Column("MAIN_BRANCH")]
        public bool MainBranch { get; set; }

        [AllowNull]
        [Column("OFFICE_PARENT_ID")]
        public long? OfficeParentId { get; set; }

        [InverseProperty(nameof(ParentOffice))]
        public virtual ICollection<Office> ChildOffice { get; set; }

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(ChildOffice))]
        public virtual Office ParentOffice { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [Required]
        [Column("OFFICE_ADDRESS")]
        [StringLength(200)]
        public string OfficeAddress { get; set; }

        [Required]
        [Column("OFFICE_PHONE_NUMBER")]
        [StringLength(15)]
        public string OfficePhoneNumber { get; set; }

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }
        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.RefZipcode_Office))]
        public virtual RefZipcode Office_RefZipcode { get; set; }
    }
}
