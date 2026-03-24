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
    public class RefZipcode : BaseEntity
    {
        public RefZipcode()
        {
            Employees = new HashSet<Employee>();
            Offices = new HashSet<Office>();
        }

        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipcodeId { get; set; }

        [Required, StringLength(10)]
        [Column("ZIPCODE")]
        public string Zipcode { get; set; }

        [Required, StringLength(50)]
        [Column("KECAMATAN")]
        public string Kecamatan { get; set; }

        [Required, StringLength(50)]
        [Column("KELURAHAN")]
        public string Kelurahan { get; set; }

        [Required, StringLength(50)]
        [Column("KOTA")]
        public string Kota { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
        public virtual ICollection<Office> Offices { get; set; }
    }
}
