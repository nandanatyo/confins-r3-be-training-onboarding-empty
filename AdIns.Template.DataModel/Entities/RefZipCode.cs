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
    public class RefZipCode : BaseEntity
    {
        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipCodeId { get ; set; }

        [Required]
        [Column("ZIPCODE")]
        [StringLength(10)]
        public string ZipCode { get; set; }

        [Required]
        [Column("KECAMATAN")]
        [StringLength(50)]
        public string Kecamatan {  get; set; }

        [Required]
        [Column("KELURAHAN")]
        [StringLength(50)]
        public string Kelurahan {  get; set; }

        [Required]
        [Column("KOTA")]
        [StringLength(50)]
        public string Kota {  get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive {  get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

        public virtual ICollection<Office> Offices { get; set; } = new List<Office>();
    }
}
