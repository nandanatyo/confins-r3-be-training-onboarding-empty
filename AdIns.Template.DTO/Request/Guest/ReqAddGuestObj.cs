using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqAddGuestObj : BaseRequestObj
    {

        public long GuestId { get; set; }
        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Id No cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id No cannot be empty")]
        public string IdNo { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsVip { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string City { get; set; }

    }
}
