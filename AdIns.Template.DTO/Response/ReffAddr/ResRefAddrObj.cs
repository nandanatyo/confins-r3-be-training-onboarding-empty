using AdIns.DataModel.Base;
using Aliyun.Acs.Kms.Model.V20160120;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Category
{
    public class ResRefAddrObj : BaseResponseObj
    {
        public long RefAddrId { get; set; }
        public string RefAddrCode { get; set; }
        public string RefAddrName { get; set; }
    }
}
