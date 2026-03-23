using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_ZIPCODE")]
    public class RefZipcode : BaseEntity
    {
        //1-m employee x
        //1-m office x

        public RefZipcode()
        {
            this.RefZipcode_Employees = new HashSet<Employee>();
            this.RefZipcode_Offices = new HashSet<Office>();
        }

        [Column("REF_ZIPCODE_ID")]
        [Key]
        public long RefZipcodeId { get; set; }

        [Column("ZIPCODE")]
        [Required]
        [StringLength(10)]
        public string Zipcode { get; set; }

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

        [InverseProperty(nameof(Employee.Employee_RefZipcode))]
        public virtual ICollection<Employee> RefZipcode_Employees { get; set; }

        [InverseProperty(nameof(Office.Office_RefZipcode))]
        public virtual ICollection<Office> RefZipcode_Offices { get; set; }
    }
}
