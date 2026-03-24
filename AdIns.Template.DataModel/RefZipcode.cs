

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel
{
    [Table("REF_ZIPCODE")]
    public partial class RefZipcode : BaseEntity
    {
        public RefZipcode()
        {
            Employees = new HashSet<Employee>();
            Offices = new HashSet<Office>();
            EmployeeHistories = new HashSet<EmployeeHistory>();
        }

        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        [Required]
        [Column("ZIPCODE")]
        [StringLength(10)]
        public string Zipcode { get; set; }

        [Required]
        [Column("KECAMATAN")]
        [StringLength(50)]
        public string Kecamatan { get; set; }

        [Required]
        [Column("KELURAHAN")]
        [StringLength(50)]
        public string Kelurahan { get; set; }

        [Required]
        [Column("KOTA")]
        [StringLength(50)]
        public string Kota { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(Employee.RefZipcodes))]
        public virtual ICollection<Employee> Employees { get; set; }

        [InverseProperty(nameof(Office.RefZipcodes))]
        public virtual ICollection<Office> Offices { get; set; }

        [InverseProperty(nameof(EmployeeHistory.RefZipcodes))]
        public virtual ICollection<EmployeeHistory> EmployeeHistories { get; set; }
    }
}