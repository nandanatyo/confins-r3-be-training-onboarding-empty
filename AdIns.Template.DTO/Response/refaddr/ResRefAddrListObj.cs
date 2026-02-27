using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.refaddr
{
    public class ResRefAddrListObj : BaseResponseObj
    {
        public List<ResRefAddrObj> ListResRefObj { get; set; }
    }
}
