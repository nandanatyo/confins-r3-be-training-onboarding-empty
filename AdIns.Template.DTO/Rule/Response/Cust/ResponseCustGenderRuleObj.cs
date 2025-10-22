using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Rule.Response.Cust
{
    public class ResponseCustGenderRuleObj : BaseResponseObj
    {
        public ResponseCustGenderRuleObj() : base() { }

        public string Gender { get; set; } = "";
        public string BankName { get; set; } = "";
    }
}
