using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddEditRangeLoanHeaderLoanDetailObj : BaseRequestObj
    {
        [StringLength(10)]
        public string LoanNo { get; set; } 

        [Required]
        [StringLength(100)]
        public string BorrowerName { get; set; }

        [Required]
        public DateTime LoanDate { get; set; }

        [Required]
        public DateTime LoanDueDate { get; set; }

        [StringLength(10)]
        public string Status { get; set; }

        public DateTime? ReturnDate { get; set; }

        public List<ReqLoanDetailObj> ListLoanDetail { get; set; }
    }
}
