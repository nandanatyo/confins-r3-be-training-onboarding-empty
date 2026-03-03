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
    public class ReqEditGuestObj : BaseRequestObj
    {
        public long GuestId { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty")]
        [StringLength(100, ErrorMessage = "Name cannot be more than 100 words")]
        public string FullName { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Email cannot be empty")]
        [StringLength(100, ErrorMessage = "Email cannot be more than 100 words")]
        public string Email { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [StringLength(15, ErrorMessage = "Id cannot be more than 15 words")]
        public string IdNo { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone number cannot be empty")]
        [StringLength(15, ErrorMessage = "Phone number cannot be more than 15 numbers")]
        public string Phone { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "VIP status cannot be empty")]
        public bool IsVip { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        [StringLength(200, ErrorMessage = "Address cannot be more than 200 words")]
        public string Address { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zipcode cannot be empty")]
        [StringLength(10, ErrorMessage = "Zipcode cannot be more than 10 words")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be more than 50 words")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kelurahan cannot be empty")]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be more than 50 words")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be more than 50 words")]
        public string City { get; set; }
    }
}
