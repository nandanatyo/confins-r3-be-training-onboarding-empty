using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderD
{
    public class ResListOrderDObj : BaseResponseObj
    {
        public List<OrderDObj> ListOrderDObj = new List<OrderDObj> { };
    }
}
