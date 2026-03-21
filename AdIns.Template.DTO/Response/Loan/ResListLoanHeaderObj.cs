using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Loan
{
    public class ResListLoanHeaderObj : BaseResponseObj
    {
        public List<ResLoanHeaderObj> ListLoanHeader { get; set; }
    }
}
