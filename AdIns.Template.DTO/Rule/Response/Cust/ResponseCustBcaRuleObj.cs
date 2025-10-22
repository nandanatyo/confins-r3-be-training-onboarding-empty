using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Rule.Response.Cust
{
    public class ResponseCustBcaRuleObj : BaseResponseObj
    {
        public ResponseCustBcaRuleObj() : base() { }

        public string IsValid { get; set; }
    }
}
