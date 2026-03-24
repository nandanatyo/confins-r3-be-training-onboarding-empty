using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.zipcode
{
    public class ReqZipcode
    {
        [Required]
        public long RefZipcodeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee phone number cannot be empty")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee phone number cannot be empty")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kota cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kota cannot be empty")]
        public string Kota { get; set; }
    }
}
