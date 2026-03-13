using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Order.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order.OrderH
{
    public class ReqAddEditOrderHAndOrderDObj : BaseRequestObj
    {
        public string IdNo { get; set; }
        public string OrderNo { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        public List<ReqOrderDObj> ListAddOrderObj { get; set; }
    }
}
