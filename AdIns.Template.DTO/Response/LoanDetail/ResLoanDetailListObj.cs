using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.LoanDetail
{
    public class ResLoanDetailListObj : BaseResponseObj
    {
        public List<ResLoanDetailObj> LoanDetails { get; set; }
    }
}
