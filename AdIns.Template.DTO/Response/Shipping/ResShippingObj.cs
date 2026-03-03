using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Shipping
{
    public class ResShippingObj
    {
        public long OrderHId { get; set; }
        public DateTime ShippingDate { get; set; }
        public string ReceiverName { get; set; }
        public string ShippingStat { get; set; }

        public List<ReqOrderHAndOrderDObj> ListOrder {get; set; }
    }
}
