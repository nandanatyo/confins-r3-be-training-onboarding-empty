using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_ZIPCODE")]
    public partial class RefZipcode : BaseEntity
    {
        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long PaymentId { get; set; }

        [Column("ZIPCODE")]
        [Required, StringLength(10)]
        public string Zipcode { get; set; }

        [Column("KECAMATAN")]
        [Required, StringLength(50)]
        public string Kecamatan { get; set; }

        [Column("KELURAHAN")]
        [Required, StringLength(50)]
        public string Kelurahan { get; set; }

        [Column("CITY")]
        [Required, StringLength(50)]
        public string City { get; set; }
    }
}

