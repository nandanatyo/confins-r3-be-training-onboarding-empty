using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddEditLoanHeaderObj : BaseRequestObj
    {
        public long? LoanHeaderId { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public List<ReqLoanDetailObj> Details { get; set; }
    }
}
