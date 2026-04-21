using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefZipcode
{
    public class ReqAddRefZipcodeObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zipcode cannot be empty")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kelurahan cannot be empty")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kota must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kota cannot be empty")]
        public string Kota { get; set; }

        public bool IsActive { get; set; }
    }
}
