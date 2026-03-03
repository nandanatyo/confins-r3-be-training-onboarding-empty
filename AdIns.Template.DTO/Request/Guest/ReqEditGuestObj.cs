using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqEditGuestObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Guest Id Cannot Be Empty!")]
        public long GuestId { get; set; }
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Full Name Cannot Be Empty!")]
        public string FullName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Email Cannot Be Empty!")]
        public string Email { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID No Cannot Be Empty!")]
        public string IdNo { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Phone Cannot Be Empty!")]
        public string Phone { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Is VIP Cannot Be Empty!")]
        public bool IsVip { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Address Cannot Be Empty!")]
        public string Address { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ZipCode Cannot Be Empty!")]
        public string ZipCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kecamatan Cannot Be Empty!")]
        public string Kecamatan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Kelurahan Cannot Be Empty!")]
        public string Kelurahan { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "City Cannot Be Empty!")]
        public string City { get; set; }
    }
}
