using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqAddShippingObj
    {
        public long OrderHId { get; set; }
        public DateTime ShippingDt { get; set; }
        public string ReciverName { get; set; }
        public string ShippingStat { get; set; }
    }
}
