using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.loan
{
    public class ResLoanDetailObj : BaseResponseObj
    {
        public long LoanDetailId { get; set; }
        public long LoanHeaderId { get; set; }
        public long BookId { get; set; }
    }
}
