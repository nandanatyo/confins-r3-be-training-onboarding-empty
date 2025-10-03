using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Rule.Request.Cust
{
    public class RequestCheckSellingRateObj : BaseRequestObj
    {
        public string Gender { get; set; }
        public int Age { get; set; }
        public string IsMarried { get; set; } 
    }
}
