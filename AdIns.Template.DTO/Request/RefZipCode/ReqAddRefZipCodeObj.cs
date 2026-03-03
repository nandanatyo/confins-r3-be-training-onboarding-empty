using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefZipCode
{
    public class ReqAddRefZipCodeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zip Code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zip Code cannot be empty")]
        public string ZipCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kelurahan cannot be empty")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "City cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "City cannot be empty")]
        public string City { get; set; }
    }
}
