using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.LoanDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddEditLoanHeaderAndLoanDetailObj : BaseRequestObj
    {
        public long LoanHeaderId { get; set; }
        public string LoanNo { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; }
        public decimal? FineAmount { get; set; }

        public List<ReqLoanDetailObj> ListLoanDetailObj { get; set; }
    }
}
