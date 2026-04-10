using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqAddOrderHAndOrderDObj : BaseRequestObj
    {
        public string IdNo { get; set; } // Ini sebenarnya adalah CustId
        public DateTime OrderDt { get; set; }
        public string OrderStat { get; set; }
        public List<ReqAddOrderDObj> ListOrderDObj { get; set; }
    }
}
