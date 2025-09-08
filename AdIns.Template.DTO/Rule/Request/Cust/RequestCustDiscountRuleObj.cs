using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Rule.Request.Cust
{
    public class RequestCustDiscountRuleObj : BaseRequestObj
    {
        public string Gender { get; set; }
        public int Age { get; set; }
    }
}
