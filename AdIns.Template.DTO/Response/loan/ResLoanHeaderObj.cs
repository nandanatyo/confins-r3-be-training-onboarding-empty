using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.loandetail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.loan
{
    public class ResLoanHeaderObj : BaseResponseObj
    {
        public long LoanHeaderId { get; set; }
        public string LoanNo { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string Status { get; set; }
        public int FineAmt { get; set; }
        public List<ResLoanDetailObj> ListLoanDetail { get; set; }
    }
}
