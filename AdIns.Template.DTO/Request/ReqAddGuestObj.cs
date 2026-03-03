using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request
{
    public class ReqAddGuestObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Full Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Full Name cannot be empty")]

        public string FullName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Email cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Email cannot be empty")]
        public string Email { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Id No cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id No cannot be empty")]
        public string IdNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Phone cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone cannot be empty")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Room Type Id cannot be empty")]
        public bool RoomTypeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zipcode cannot be empty")]
        public string Zipcode { get; set; }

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
