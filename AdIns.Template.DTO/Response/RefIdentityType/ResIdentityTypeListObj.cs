using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefIdentityType
{
    public class ResIdentityTypeListObj : BaseResponseObj
    {
        public List<ResIdentityTypeObj> IdentityTypeList { get; set; }
    }
}
