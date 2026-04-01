using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REFF_OFFICE")]
    public class ReffOffice : BaseEntity
    {
        [Column("REF_OFFICE_ID")]
        [Key]
        public long RefOfficeId { get; set; }

        [Column("OFFICE_CODE")]
        [AllowNull]
        [StringLength(10)]
        public string? OfficeCode { get; set; }

        [Column("OFFICE_NAME")]
        [AllowNull]
        [StringLength(50)]
        public string? OfficeName { get; set; }

        [Column("ADDR")]
        [Required]
        [StringLength(100)]
        public string Addr { get; set; }

        [Column("RT")]
        [Required]
        [StringLength(3)]
        public string Rt { get; set; }

        [Column("RW")]
        [Required]
        [StringLength(3)]
        public string Rw { get; set; }

        [Column("ZIPCODE")]
        [Required]
        [StringLength(5)]
        public string Zipcode { get; set; }

        [Column("PHN_AREA")]
        [AllowNull]
        [StringLength(4)]
        public string? PhnArea { get; set; }

        [Column("PHN")]
        [AllowNull]
        [StringLength(20)]
        public string? Phn { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        [StringLength(1)]
        public char IsActive { get; set; }
    }
}
