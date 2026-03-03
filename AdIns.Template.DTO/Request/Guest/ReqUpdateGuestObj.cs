using System;
using System.ComponentModel.DataAnnotations;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Guest
{
	public class ReqUpdateGuestObj : BaseRequestObj
    {
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(15)]
        public string IdNo { get; set; }

        [StringLength(15)]
        public string Phone { get; set; }

        public bool IsVip { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [StringLength(10)]
        public string Zipcode { get; set; }

        [StringLength(50)]
        public string Kecamatan { get; set; }

        [StringLength(50)]
        public string Kelurahan { get; set; }

        [StringLength(50)]
        public string City { get; set; }
    }
}

