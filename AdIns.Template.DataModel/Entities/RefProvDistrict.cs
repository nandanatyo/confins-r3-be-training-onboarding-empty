using AdIns.DataModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    // Untuk kasih tau ini table REF_PROV_DISTRICT
    [Table("REF_PROV_DISTRICT")]
    [Index(nameof(ParentId), Name = "IX_REF_PROV_DISTRICT_PARENT")]
    public partial class RefProvDistrict : BaseEntity
    {
        public RefProvDistrict() { 
            RefZipCodes = new HashSet<RefZipCode>();
            // Untuk grouping
            // Misalkan Jakarta isinya ada Jakarta barat, jakarta utara dkk 
            // store it here
            RefProvDistricts = new HashSet<RefProvDistrict>();
        }

        // Primary Key 
        [Key]
        [Column("REF_PROV_DISTRICT_ID")]
        // bigint -> long
        public long RefProvDistrictId { get; set; }

        [Column("PROV_DISTRICT_CODE")]
        // NOT NULL
        [Required]
        // Something like varchar(50), Kalau gk pakai nanti jadi TEXT
        [StringLength(50)]
        public string ProvDistrictCode {  get; set; }

        [Column("PROV_DISTRICT_NAME")]
        [Required]
        [StringLength(100)]
        public string ProvDistrictName { get; set; }

        [Column("DISTRICT_REG_RPT_CODE")]
        [StringLength(50)]
        public string DistrictRegRptCode { get; set; }

        [Column("TYPE")]
        [Required]
        [StringLength(100)]
        public string Type { get; set; }

        [Column("PARENT_ID")]
        public long? ParentId {  get; set; }

        [Column("IS_ACTIVE")]
        // Kalau byte -> bool
        public bool IsActive {  get; set; }

        [Column("PHN_AREA")]
        [StringLength(20)]
        public string PhnArea {  get; set; }


        // Region Primary Key
        // Return the connection that was requested from the RefZipCode through the RefProvDistricts that was made with inverseProperty
        [InverseProperty(nameof(RefZipCode.RefProvDistricts))]
        // The collection of refzipcodes which connects it to the refzipcodes that the district has
        public virtual ICollection<RefZipCode> RefZipCodes { get; set; }

        [InverseProperty(nameof(RefProvDistrict.RefProvDistrictParents))]
        public virtual ICollection<RefProvDistrict> RefProvDistricts { get; set; }

        // Region Foreign Key
        [ForeignKey(nameof(ParentId))]
        [InverseProperty("RefProvDistricts")]
        public virtual RefProvDistrict RefProvDistrictParents { get; set; }


    }
}
