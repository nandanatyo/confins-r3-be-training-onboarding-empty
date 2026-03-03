using AdIns.DataModel;
using Amazon.Runtime.Internal;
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
        //constructor kalo butuh
        //entity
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

        [Column("CITY")]
        [StringLength(50)]
        [Required]
        public string City { get; set; }

        //inverse property
    }
}
