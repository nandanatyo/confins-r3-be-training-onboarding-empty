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
        public string OrderNo { get; set; }
        public DateTime OrderDT { get; set; }
        public long CustId { get; set; }
        public string IdNo { get; set; }
        public string OrderStat { get; set; }
        public string Notes { get; set; }
        public List<ReqAddOrderDObj> ListAddOrderDObj { get; set; } = new List<ReqAddOrderDObj>();
    }
}
