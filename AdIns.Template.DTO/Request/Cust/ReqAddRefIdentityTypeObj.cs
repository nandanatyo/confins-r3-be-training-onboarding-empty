using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddRefIdentityTypeObj : BaseRequestObj
    {
        public string IdentityTypeCode { get; set; }
        public string IdentityTypeName { get; set; }

    }
}
