using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Shipping
{
    public class ResShippingObj : BaseResponseObj
    {
        public long ShippingId { get; set; }
        public long OrderHId { get; set; }
        public DateTime ShippingDt { get; set; }
        public string ReceiverName { get; set; }
        public string ShippingStat { get; set; }
        public string OrderStat { get; set; }
        public string Notes { get; set; }
    }
}
