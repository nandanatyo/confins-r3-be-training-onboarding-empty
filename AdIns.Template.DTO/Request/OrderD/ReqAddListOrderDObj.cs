using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Response.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddListOrderDObj : BaseRequestObj
    {
        public List<OrderDObj> ListOrderDs { get; set; }
    }
}
