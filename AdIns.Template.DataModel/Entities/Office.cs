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
            ChildrenOffices = new HashSet<Office>();
            OfficeEmployees = new HashSet<Employee>();
        }

        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

        [Column("OFFICE_CODE")]
        [Required, StringLength(13)]
        public string OfficeCode { get; set; }

        [Column("OFFICE_NAME")]
        [Required, StringLength(100)]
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
        [Required, StringLength(200)]
        public string OfficeAddress { get; set; }

        [Column("OFFICE_PHONE_NUMBER")]
        [Required, StringLength(15)]
        public string OfficePhoneNumber { get; set; }

        [Column("REF_ZIPCODE_ID")]
        [Required]
        public long RefZipcodeId { get; set; }

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(ChildrenOffices))]
        public virtual Office ParentOffice { get; set; }

        [InverseProperty(nameof(ParentOffice))]
        public virtual ICollection<Office> ChildrenOffices { get; set; }

        [InverseProperty(nameof(RefZipcode.ZipcodeOffices))]
        public virtual RefZipcode OfficeZipcode { get; set; }

        [InverseProperty(nameof(Employee.EmpsOffice))]
        public virtual ICollection<Employee> OfficeEmployees { get; set; }
    }
}
