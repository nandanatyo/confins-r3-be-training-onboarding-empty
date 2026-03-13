using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.OrderD;

namespace AdIns.Template.DTO.Request.OrderH
{
    public class ReqAddOrderHAndOrderDObj : BaseRequestObj
    {
        public DateTime OrderDt { get; set; }
        public string IdNo { get; set; }
        public string OrderNo { get; set; }
        public string OrderStat { get; set; }
        public string? Notes { get; set; }
        public long CustId { get; set; }
        public decimal Price { get; set; }
        public string ProductName { get; set; }
        public long OrderHId { get; set; }

        //public decimal TotalAmount { get; set; }
        public List<ReqOrderDObj> ListOrderD { get; set; }
    }
}
