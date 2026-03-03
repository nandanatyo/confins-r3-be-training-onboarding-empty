using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Guest
{
	public class ReqAddGuestObj: BaseRequestObj
	{
        [Required(ErrorMessage = "Full name is required!"), StringLength(100)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required!"), StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Identity No is required!"), StringLength(15)]
        public string IdNo { get; set; }

        [Required(ErrorMessage = "Phone is required!"), StringLength(15)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "VIP informatin is required!")]
        public bool IsVip { get; set; }

        [Required(ErrorMessage = "Address is required!"), StringLength(200)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Zipcode is required!"), StringLength(10)]
        public string Zipcode { get; set; }

        [Required(ErrorMessage = "Kecamatan is required!"), StringLength(50)]
        public string Kecamatan { get; set; }

        [Required(ErrorMessage = "Kelurahan is required!"), StringLength(50)]
        public string Kelurahan { get; set; }

        [Required(ErrorMessage = "City is required!"), StringLength(50)]
        public string City { get; set; }
    }
}