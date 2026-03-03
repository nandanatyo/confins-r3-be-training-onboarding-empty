using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Category
{
    public class ResRefAddrListObj : BaseResponseObj
    {
        public List<ResRefAddrObj> ListRefAddrobj { get; set; }
    }
}
