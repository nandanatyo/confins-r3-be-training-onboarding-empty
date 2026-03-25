using AdIns.DataModel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
        public long RefZipCodeId { get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

        [ForeignKey(nameof(RefZipCodeId))]
        public virtual RefZipCode RefZipCode { get; set; }

        [ForeignKey(nameof(OfficeParentId))]
        public virtual Office? OfficeParent { get; set; }

        public virtual ICollection<Office> ChildOffices { get; set; } = new List<Office>();
    }
}
