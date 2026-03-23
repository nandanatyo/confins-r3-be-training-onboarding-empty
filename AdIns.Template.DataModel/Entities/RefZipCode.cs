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
    [Table("REF_ZIPCODE")]
    public partial class RefZipCode : BaseEntity
    {
        public RefZipCode()
        {
            RefZipCode_Employee = new HashSet<Employee>();
            RefZipCode_Office = new HashSet<Office>();
            RefZipCode_EmployeeHistory = new HashSet<EmployeeHistory>();
        }

        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipCodeId { get; set; }

        [Column("ZIPCODE")]
        [Required]
        [StringLength(10)]
        public string ZipCode { get; set; }

        [Column("KECAMATAN")]
        [Required]
        [StringLength(50)]
        public string Kecamatan { get; set; }

        [Column("KELURAHAN")]
        [Required]
        [StringLength(50)]
        public string Kelurahan { get; set; }

        [Column("KOTA")]
        [Required]
        [StringLength(50)]
        public string Kota { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        [InverseProperty(nameof(Employee.Employee_RefZipCode))]
        public virtual ICollection<Employee> RefZipCode_Employee { get; set; }

        [InverseProperty(nameof(Office.Office_RefZipCode))]
        public virtual ICollection<Office> RefZipCode_Office { get; set; }

        [InverseProperty(nameof(EmployeeHistory.EmployeeHistory_RefZipCode))]
        public virtual ICollection<EmployeeHistory> RefZipCode_EmployeeHistory { get; set; }
    }
}
