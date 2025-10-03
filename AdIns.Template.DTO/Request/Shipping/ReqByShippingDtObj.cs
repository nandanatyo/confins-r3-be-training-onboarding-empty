using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqByShippingDtObj : BaseRequestObj
    {
        public DateTime ShippingDt { get; set; }
    }
}
