using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqShippingObj : BaseRequestObj
    {
        public long OrderHId { get; set; }
        public DateTime ShippingDate { get; set; }
        public string ReceiverName { get; set; }
        public string ShippingStat { get; set; }
    }
}
