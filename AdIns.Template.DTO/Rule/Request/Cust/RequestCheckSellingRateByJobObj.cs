using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Rule.Request.Cust
{
    public class RequestCheckSellingRateByJobObj : BaseRequestObj
    {
        public string JobName { get; set; }
        public decimal Income { get; set; }
        public int Tenor { get; set; } 
    }
}
