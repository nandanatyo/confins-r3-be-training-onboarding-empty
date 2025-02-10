using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqGuestObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        public string FullName { get; set; }

        [DataType(DataType.EmailAddress)]
        [StringLength(100, ErrorMessage = "Email cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Email cannot be empty")]
        public string Email { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Id Number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id Number cannot be empty")]
        public string IdNo  { get; set; }

        [DataType(DataType.PhoneNumber)]
        [StringLength(15, ErrorMessage = "Phone cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone cannot be empty")]
        public string Phone { get; set; }

        [AllowNull]
        public Boolean IsVip { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "ID No cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID No cannot be empty")]
        public string Zipcode { get; set; }

        [AllowNull]
        public string Kecamatan { get; set; }

        [AllowNull]
        public string Kelurahan { get; set; }

        [AllowNull]
        public string City { get; set; }
    }
}
