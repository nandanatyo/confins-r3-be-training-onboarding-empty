using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.OrderD;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace AdIns.Template.DTO.Request.OrderH
{
    public class ReqAddOrderHAndOrderDObj : BaseRequestObj
    {
        //public long OrderHId { get; set; }
        public string IdNo { get; set; }
        public string OrderNo { get; set; }
        //public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        public string OrderStat { get; set; }
        public List<ReqAddOrderDObj> ListAddOrderDObj { get; set; }
    }
}
