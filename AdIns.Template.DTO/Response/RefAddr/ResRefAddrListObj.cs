using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.RefAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Refaddr
{
    public class ResRefAddrListObj: BaseResponseObj
    {
        public List<ResRefAddrObj> ListRefaddrObj { get; set; }
    }
}
