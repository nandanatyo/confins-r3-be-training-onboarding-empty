using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.RefIdentityType
{
    public class ResListRefIdentityTypeObj: BaseResponseObj
    {
        public List<ResRefIdentityTypeObj> ListIdentityType {  get; set; }
    }
}
