using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Response.RefIdentityType
{
    public class ResListRefIdentityTypeObj : BaseResponseObj
    {
        public List<ResRefIdentityTypeObj> ListIdentityType { get; set; }
    }
}