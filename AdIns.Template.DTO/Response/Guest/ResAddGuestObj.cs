using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Guest
{
    public class ResAddGuestObj : BaseResponseObj
    {
        public long GuestId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string IdNo { get; set; }
        public string Phone { get; set; }
        public Boolean IsVip { get; set; }
        public string Address { get; set; }
        public string Zipcode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string City { get; set; }
    }
}
