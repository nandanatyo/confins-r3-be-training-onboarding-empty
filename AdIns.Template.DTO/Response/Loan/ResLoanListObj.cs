using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Loan
{
    public class ResLoanListObj : BaseResponseObj
    {
        public List<ResLoanObj> ResLoanList { get; set; }
    }
}
