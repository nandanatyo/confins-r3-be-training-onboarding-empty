using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResListOrderDObj : BaseResponseObj
    {
        public List<ReqOrderDObj> ListOrderD { get; set; }
    }
}
