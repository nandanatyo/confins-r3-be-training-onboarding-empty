using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Order.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order.OrderD
{
    public class ResOrderDListObj : BaseResponseObj
    {
        public List<ResOrderDObj> ListOrderDs { get; set; }
    }
}
