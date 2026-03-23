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
        //constructor 1 to many | EMPLOYEE
        public Office()
        {
            Employees = new HashSet<Employee>();
            ChildOffices = new HashSet<Office>();
        }

        //Entity
        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

        [Column("OFFICE_CODE")]
        [StringLength(13)]
        [Required]
        public string OfficeCode { get; set; }

        [Column("OFFICE_NAME")]
        [StringLength(100)]
        [Required]
        public string OfficeName { get; set; }

        [Column("MAIN_BRANCH")]
        [Required]
        public bool MainBranch { get; set; }

        //Foreign Key to self
        [Column("OFFICE_PARENT_ID")]
        public long? OfficeParentId { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [Column("OFFICE_ADDRESS")]
        [StringLength(200)]
        [Required]
        public string OfficeAddress { get; set; }

        [Column("OFFICE_PHONE_NUMBER")]
        [StringLength(15)]
        [Required]
        public string OfficePhoneNumber { get; set; }

        //Foreign Key REF_ZIPCODE
        [Column("REF_ZIPCODE_ID")]
        [Required]
        public long RefZipcodeId { get; set; }

        //InverseProperty
        [InverseProperty(nameof(Employee.Offices))]
        public virtual ICollection<Employee> Employees { get; set; }

        //Self FOreign key
        [ForeignKey(nameof(OfficeParentId))]
        [InverseProperty(nameof(ChildOffices))]
        public virtual Office ParentOffices { get; set; }

        [InverseProperty(nameof(ParentOffices))]
        public virtual ICollection<Office> ChildOffices { get; set; }

        //Foreign Key REF_ZIPCODE
        [ForeignKey(nameof(RefZipcodeId))]
        [InverseProperty(nameof(RefZipcode.Offices))]
        public virtual RefZipcode RefZipcodes { get; set; }
    }
}
