using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Rule.Response.Cust
{
    public class ResponseListCustFamilyRuleObj : BaseResponseObj
    {
        public ResponseListCustFamilyRuleObj() : base() { }
        public List<string> familyCategoryObj { get; set; } = new List<string>();
    }
}
