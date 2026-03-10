using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.RefIdentityType;
using System.Collections.Generic;

using AdIns.Template.DTO.Response.CustomObj;

using System;


using System.Linq;

using System.Text;

using System.Threading.Tasks;
 
namespace AdIns.Template.DTO.Response.RefIdentityType

{

    public class ResListRefIdentityTypeObj : BaseResponseObj

    {

        public List<ResRefIdentityTypeObj> ListIdentityType { get; set; }

    }

}

