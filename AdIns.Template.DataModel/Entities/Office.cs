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
    public class Office : BaseEntity
    {
        public Office()
        {
            Employees = new HashSet<Employee>();
            ChildOffices = new HashSet<Office>();
        }

        [Key]
        [Column("OFFICE_ID")]
        public long OfficeId { get; set; }

        [Required, StringLength(13)]
        [Column("OFFICE_CODE")]
        public string OfficeCode { get; set; }

        [Required, StringLength(100)]
        [Column("OFFICE_NAME")]
        public string OfficeName { get; set; }

        [Required]
        [Column("MAIN_BRANCH")]
        public bool MainBranch { get; set; }

        [Column("OFFICE_PARENT_ID")]
        public long? OfficeParentId { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [Required, StringLength(200)]
        [Column("OFFICE_ADDRESS")]
        public string OfficeAddress { get; set; }

        [Required, StringLength(15)]
        [Column("OFFICE_PHONE_NUMBER")]
        public string OfficePhoneNumber { get; set; }

        [Required]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        // 🔗 Navigation
        [ForeignKey(nameof(OfficeParentId))]
        public virtual Office ParentOffice { get; set; }

        public virtual ICollection<Office> ChildOffices { get; set; }

        [ForeignKey(nameof(RefZipcodeId))]
        public virtual RefZipcode RefZipcode { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}
