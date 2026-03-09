using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefIdentityType
{
    public class ResRefIdentityTypeObj : BaseResponseObj
    {
        public long RefIdentityTypeId { get; set; }
        public string IdentityTypeName { get; set; }
        public string IdentityTypeCode { get; set; }

    }
}
