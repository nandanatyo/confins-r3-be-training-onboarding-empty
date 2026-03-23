using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_ZIPCODE")]
    public partial class RefZipcode : BaseEntity
    {
        public RefZipcode()
        {
            RefZipcode_Employee = new HashSet<Employee>();
            RefZipcode_Office = new HashSet<Office>();
        }
        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        [InverseProperty(nameof(Employee.Employee_RefZipcode))]
        public virtual ICollection<Employee> RefZipcode_Employee { get; set; }

        [InverseProperty(nameof(Office.Office_RefZipcode))]
        public virtual ICollection<Office> RefZipcode_Office { get; set; }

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
    }
}
