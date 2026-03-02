using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderH
{
    public class ResOrderHListObj : BaseResponseObj
    {
        public List<ResOrderHObj> ListOrderHObj { get; set; }
    }
}
