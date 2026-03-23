using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_ZIPCODE")]
    public partial class RefZipcode: BaseEntity
    {
        // Relationship
        public RefZipcode()
        {
            RefZipcode_Employee = new HashSet<Employee>();
            RefZipcode_Office = new HashSet<Office>();
        }
        // Entity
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
        public string Kecamatan {  get; set; }

        [Column("KELURAHAN")]
        [Required]
        [StringLength(50)]
        public string Kelurahan { get; set; }

        [Column("KOTA")]
        [Required]
        [StringLength(50)]
        public string Kota {  get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive { get; set; }
        // Inverse Property
        [InverseProperty(nameof(Employee.Employee_RefZipcode))]
        public virtual ICollection<Employee> RefZipcode_Employee { get; set; }

        [InverseProperty(nameof(Office.Office_RefZipcode))]
        public virtual ICollection<Office> RefZipcode_Office { get; set; }
    }
}
