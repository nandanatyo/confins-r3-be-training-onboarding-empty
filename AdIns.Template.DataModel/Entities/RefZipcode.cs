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
        public RefZipcode()
        {
            Employees = new HashSet<Employee>();
            Offices = new HashSet<Office>();
        }

        [Key]
        [Column("REF_ZIPCODE_ID")]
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

        // inverse property
        [InverseProperty(nameof(Employee.RefZipcodes))]
        public virtual ICollection<Employee> Employees { get; set; }

        [InverseProperty(nameof(Office.RefZipcodes))]
        public virtual ICollection<Office> Offices { get; set; }
    }
}
