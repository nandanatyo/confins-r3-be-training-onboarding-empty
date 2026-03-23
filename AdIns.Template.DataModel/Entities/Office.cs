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
            Employees = new HashSet<Employee>();
            ChildOffices = new HashSet<Office>();
        }

        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

        [Column("OFFICE_CODE")]
        [Required]
        [StringLength(20)]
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
        public long RefZipcodeId { get; set; }

        // 🔗 RELATION

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(Office.ChildOffices))]
        public virtual Office ParentOffice { get; set; }

        [InverseProperty(nameof(Office.ParentOffice))]
        public virtual ICollection<Office> ChildOffices { get; set; }

        [InverseProperty(nameof(Employee.Offices))]
        public virtual ICollection<Employee> Employees { get; set; }

        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.Offices))]
        public virtual RefZipcode RefZipcodes { get; set; }
    }
}
