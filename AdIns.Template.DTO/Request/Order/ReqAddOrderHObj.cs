using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Shipping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqAddOrderHObj : BaseRequestObj
    {
        public string CustIdNo { get; set; }
        //public string OrderNo { get; set; }
        //public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        public ReqListOrderDObj ListOrderDs { get; set; }
        public ReqShippingObj reqShippingObj { get; set; }
    }
}
