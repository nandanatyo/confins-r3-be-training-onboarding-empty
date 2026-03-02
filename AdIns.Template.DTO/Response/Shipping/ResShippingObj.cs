using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Shipping
{
    public class ResShippingObj : BaseResponseObj
    {
        public long OrderHId { get; set; }
        public DateTime ShippingDate { get; set; }
        public string ReceiverName { get; set; }
        public string ShippingState { get; set; }
    }
}
