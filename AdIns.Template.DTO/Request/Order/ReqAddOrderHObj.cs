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
        public string OrderNo { get; set; }
        public string CustIdNo { get; set; }
        public DateTime OrderDt { get; set; }
        public List<ReqOrderDObj> ListOrderDs { get; set; }
        public DateTime ShippingDt { get; set; }
        public string ReciverName { get; set; }
        public string ShippingStat { get; set; }
        //public ReqShippingObj reqShippingObj { get; set; }
    }
}
