using AdIns.DataModel.Base;
using AdIns.DataModel.Query;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResListOrderDObj : BaseResponseObj
    {
        public List<OrderDObj> ListOrderDObj { get; set; }
    }
}
