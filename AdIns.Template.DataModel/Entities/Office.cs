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
    [Table("Office")]
    public partial class Office : BaseEntity
    {
        // Relationship
        public Office()
        {
            Employees = new HashSet<Employee>();
            ChildOffice = new HashSet<Office>();
        }

        // Entity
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
        [ForeignKey(nameof(OfficeParentId))]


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
        [ForeignKey(nameof(RefZipcodeId))]


        // Inverse Property
        // one end
        [InverseProperty(nameof(Employee.Offices))]
        public virtual ICollection<Employee> Employees { get; set; }


        [InverseProperty(nameof(ParentOffice))]
        public virtual ICollection<Office> ChildOffice { get; set; }



        // many end
        [InverseProperty(nameof(RefZipcode.Offices))]
        public virtual RefZipcode RefZipcodes { get; set; }


        [InverseProperty(nameof(ChildOffice))]
        public virtual Office ParentOffice { get; set; }
    }
}
