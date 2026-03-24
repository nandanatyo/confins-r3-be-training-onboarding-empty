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
            Employees = new HashSet<Employee>();
            ChildOffices = new HashSet<Office>();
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

        [Column("OFFICE_PARENT_ID")]
        [AllowNull]
        public long? OfficeParentId { get; set; }

        [Column("REF_ZIP_CODE_ID")]
        [Required]
        public long RefZipCodeId { get; set; }

        [ForeignKey(nameof(RefZipCodeId))]
        [InverseProperty(nameof(Entities.RefZipCode.Offices))]
        public virtual RefZipCode RefZipCode { get; set; }

        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(ChildOffices))]
        public virtual Office ParentOffice { get; set; }

        [InverseProperty(nameof(ParentOffice))]
        public virtual ICollection<Office> ChildOffices { get; set; }

        [InverseProperty(nameof(Employee.Office))]
        public virtual ICollection<Employee> Employees { get; set; }
    }
}
