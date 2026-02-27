using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.refaddress
{
    public class ResRefAddressObj : BaseResponseObj
    {
        public long RefAddrId { get; set; }
        public string RefAddrCode { get; set; }
        public string RefAddrName { get; set; }
    }
}
