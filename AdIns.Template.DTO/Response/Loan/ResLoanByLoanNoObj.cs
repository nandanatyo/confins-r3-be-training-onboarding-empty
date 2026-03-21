using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Loan
{

    public class ResLoanByLoanNoObj
    {
        public long LoanHeaderId { get; set; }
        public string LoanNo { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public string Status { get; set; }

        public List<ResLoanDetailBookObj> Books { get; set; }
    }
}