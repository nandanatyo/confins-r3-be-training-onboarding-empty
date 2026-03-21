using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.loan
{
    public class ReqEditLoanObj
    {
        public long LoanHeaderId { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDueDate { get; set; }
        public string Status { get; set; }
    }
}
