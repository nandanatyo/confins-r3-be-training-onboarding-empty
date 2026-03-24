using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel
{
    [Table("OFFICE")]
    public partial class Office : BaseEntity
    {
        public Office()
        {
            Employees = new HashSet<Employee>();
            ChildOffices = new HashSet<Office>();
        }

        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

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

        [Column("OFFICE_PARENT_ID")]
        public long? OfficeParentId { get; set; }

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

        // Relationship
        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.Offices))]
        public virtual RefZipcode RefZipcodes { get; set; }

        [InverseProperty(nameof(Employee.Offices))]
        public virtual ICollection<Employee> Employees { get; set; }

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(ChildOffices))]
        public virtual Office ParentOffice { get; set; }

        [InverseProperty(nameof(ParentOffice))]
        public virtual ICollection<Office> ChildOffices { get; set; }
    }
}