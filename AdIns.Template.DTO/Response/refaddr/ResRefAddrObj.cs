using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.refaddr
{
    public class ResRefAddrObj : BaseResponseObj
    {
        public long RefAddrId { get; set; }
        public string RefAddrCode { get; set; }
        public string RefAddrName { get; set; }
    }
}
