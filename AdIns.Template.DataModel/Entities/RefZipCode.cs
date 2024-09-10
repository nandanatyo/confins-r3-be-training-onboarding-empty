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
    [Table("REF_ZIPCODE")]
    // Foreign Key Index created manually from the code
    [Index(nameof(RefProvDistrictId),Name ="IX_REF_ZIPCODE_REF_PROV_DISTRICT_ID")]
    public partial class RefZipCode : BaseEntity
    {

        [Key]
        [Column("REF_ZIPCODE_ID")]
        public long RefZipCodeId { get; set; }

        [Column("AREA_CODE_1")]
        [Required]
        [StringLength(50)]
        public string AreaCode1 { get; set; }

        [Column("AREA_CODE_2")]
        [Required]
        [StringLength(50)]
        public string AreaCode2 { get; set;}

        [Column("CITY")]
        [Required]
        [StringLength(50)] 
        public string City {  get; set; }

        [Column("ZIPCODE")]
        [Required]
        [StringLength(50)]
        public string ZipCode { get; set; }

        [Column("REF_PROV_DISTRICT_ID")]
        [Required]
        public long RefProvDistrictId { get; set; }

        [Column("SUB_ZIPCODE")]
        [Required]
        [StringLength(50)]
        public string SubZipCode { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public bool IsActive {  get; set; }

      
        // Specify column from the current table which becomes the foreign key
        [ForeignKey(nameof(RefProvDistrictId))]
        // Alias for the connection between refzipcode and refprovdistrict
        [InverseProperty("RefZipCodes")]
        // This property will be used to access the related RefProvDistrict entity from an instance of this entity. 
        public virtual RefProvDistrict RefProvDistricts { get; set; }

    }
}
