using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.loan
{
    public class ReqReturnLoanObj
    {
        public long LoanHeaderId { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}
