using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqAddEditGuestObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Full name cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Full name cannot be empty")]
        public string FullName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Email cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Email cannot be empty")]
        public string Email { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Id number cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id number cannot be empty")]
        public string IdNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Phone cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone cannot be empty")]
        public string Phone { get; set; }
        public bool IsVip { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address cannot be empty")]
        public string Address { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Zipcode cannot be longer than 10 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Zipcode cannot be empty")]
        public string Zipcode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kecamatan cannot be longer than 50 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan cannot be empty")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Kelurahan cannot be longer than 50 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kelurahan cannot be empty")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "City cannot be longer than 50 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "City number cannot be empty")]
        public string City { get; set; }
    }
}
