using AdIns.DataModel;
using DocumentFormat.OpenXml.Drawing;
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
    public partial class RefZipcode : BaseEntity
    {
        //Constructor 1 to many |  OFFICE & EMPLOYEE
        public RefZipcode() {
            Offices = new HashSet<Office>();
            Employees = new HashSet<Employee>();
        }

        //Entity
        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        [Column("ZIPCODE")]
        [StringLength(10)]
        [Required]
        public string Zipcode { get; set; }

        [Column("KECAMATAN")]
        [StringLength(50)]
        [Required]
        public string Kecamatan { get; set; }

        [Column("KELURAHAN")]
        [StringLength(50)]
        [Required]
        public string Kelurahan { get; set; }

        [Column("KOTA")]
        [StringLength(50)]
        [Required]
        public string Kota { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }

        //Inverse property

        //1 to many | OFFICE
        [InverseProperty(nameof(Office.RefZipcodes))]
        public virtual ICollection<Office> Offices { get; set; }

        //1 to many | EMPLOYEE
        [InverseProperty(nameof(Employee.RefZipcodes))]
        public virtual ICollection<Employee> Employees { get; set; }
    }
}
