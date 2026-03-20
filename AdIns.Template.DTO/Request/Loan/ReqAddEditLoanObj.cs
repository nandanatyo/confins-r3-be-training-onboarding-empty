using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddEditLoanObj : BaseRequestObj
    {
        public long? LoanHeaderId { get; set; } // null = ADD

        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public List<ReqLoanDetailObj> LoanDetails { get; set; }
    }
}
