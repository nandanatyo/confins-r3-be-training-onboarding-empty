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
    [Table("OFFICE")]
    public partial class Office : BaseEntity
    {
        public Office()
        {
            Office_Employee = new HashSet<Employee>();
            Office_Child = new HashSet<Office>();
            Office_EmployeeHistory = new HashSet<EmployeeHistory>();
        }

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
        public long? OfficeParentId { get; set; }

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

        [Column("REF_ZIPCODE_ID")]
        [Required]
        public long RefZipCodeId { get; set; }

        // Inverse Property

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(Office.Office_Child))]
        public virtual Office Office_Parent { get; set; }

        [InverseProperty(nameof(Office.Office_Parent))]
        public virtual ICollection<Office> Office_Child { get; set; }

        [InverseProperty(nameof(Employee.Employee_Office))]
        public virtual ICollection<Employee> Office_Employee { get; set; }

        [InverseProperty(nameof(EmployeeHistory.EmployeeHistory_Office))]
        public virtual ICollection<EmployeeHistory> Office_EmployeeHistory { get; set; }

        [ForeignKey(nameof(RefZipCodeId))]
        [InverseProperty(nameof(RefZipCode.RefZipCode_Office))]
        public virtual RefZipCode Office_RefZipCode { get; set; }
    }
}
