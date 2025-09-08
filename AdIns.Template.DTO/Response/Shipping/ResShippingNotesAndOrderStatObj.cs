using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Shipping
{
    public class ResShippingNotesAndOrderStatObj : BaseResponseObj
    {
        public string OrderStat { get; set; }
        public string Notes { get; set; }
    }
}
