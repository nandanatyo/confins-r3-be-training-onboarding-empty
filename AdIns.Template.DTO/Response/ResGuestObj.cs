using AdIns.DataModel.Base;
using Aliyun.Acs.Kms.Model.V20160120;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response
{
    public class ResGuestObj : BaseResponseObj
    {
        public long GuestID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string IDNo { get; set; }
        public string Phone { get; set; }
        public bool IsVip { get; set; }
        public string Address { get; set; }
        public string ZipCode { get; set; }
        public string Kecamatan { get; set; }
        public string Kelurahan { get; set; }
        public string City { get; set; }
    }
}
