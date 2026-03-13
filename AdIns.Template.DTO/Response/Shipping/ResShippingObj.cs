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
    public class ResShippingObj: BaseResponseObj
    {
        public DateTime ShippingDt { get; set; }
        public string ReciverName { get; set; }
        public string ShippingStat { get; set; }
    }
}
