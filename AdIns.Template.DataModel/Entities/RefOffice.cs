using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    //Table Name
    [Table("REF_OFFICE")]
    public partial class RefOffice : BaseEntity
    {
        //Relationship
        public RefOffice() 
        {
            OfficeBankAccs = new HashSet<OfficeBankAcc>();
            OthTrxDs = new HashSet<OthTrxD>();
        }

        //Entity
        [Key]
        [Column("REF_OFFICE_ID")]
        public long RefOfficeId { get; set; }

        [Column("OFFICE_CODE")]
        [StringLength(10)]
        public string? OfficeCode { get; set; }

        [Column("OFFICE_NAME")]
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
        [StringLength(4)]
        public string? PhnArea { get; set; }

        [Column("PHN")]
        [StringLength(20)]
        public string? Phn { get; set; }

        //Inverse Property
        [InverseProperty(nameof(OfficeBankAcc.RefOffices))]
        public virtual ICollection<OfficeBankAcc> OfficeBankAccs { get; set; }

        [InverseProperty(nameof(OthTrxD.RefOffices))]
        public virtual ICollection<OthTrxD> OthTrxDs { get; set; }
    }
}
