using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.loandetail;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.loanheader
{
    public class ReqAddEditLoanHeaderObj : BaseRequestObj
    {
        public long LoanHeaderId { get; set; }
        [Required]
        public string BorrowerName { get; set; }
        [Required]
        public DateTime LoanDate { get; set; }
        [Required]
        public DateTime LoanDueDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string Status { get; set; }
        public List<ReqLoanDetailObj> ListLoanDetail { get; set; }
    }
}
