using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefIdentityType
{
    public class ResIdentityTypeObj: BaseResponseObj
    {
        public long RefIdentityTypeId { get; set; }
        public string RefIdentityTypeCode { get; set; }
        public string RefIdentityTypeName { get; set; }
    }
}
