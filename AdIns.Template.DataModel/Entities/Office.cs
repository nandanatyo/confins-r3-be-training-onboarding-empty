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
    [Table("OFFICE")]
    public class Office : BaseEntity
    {
        //1-m employee x
        //m-1 ref_zipcode x
        //1-m office x

        public Office()
        {
            this.Office_Employees = new HashSet<Employee>();
            this.ChildOffices = new HashSet<Office>();
        }

        [Column("OFFICE_ID")]
        [Key]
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
        [AllowNull]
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
        public long RefZipcodeId { get; set; }

        [InverseProperty(nameof(Employee.Employee_Office))]
        public virtual ICollection<Employee> Office_Employees { get; set; }

        [InverseProperty(nameof(Office.ParentOffice))]
        public virtual ICollection<Office> ChildOffices { get; set; }

        [InverseProperty(nameof(Office.ChildOffices))]
        [ForeignKey(nameof(OfficeParentId))]
        public virtual Office ParentOffice { get; set; }

        [InverseProperty(nameof(RefZipcode.RefZipcode_Offices))]
        [ForeignKey(nameof(RefZipcodeId))]
        public virtual RefZipcode Office_RefZipcode { get; set; }
    }
}
