using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.LoanDetail
{
    public class ReqLoanDetailObj : BaseRequestObj
    {
        public long LoanHeaderId { get; set; }
        public long BookId { get; set; }
    }
}
