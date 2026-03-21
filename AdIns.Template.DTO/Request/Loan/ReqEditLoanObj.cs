using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqEditLoanObj : BaseRequestObj
    {
        public long LoanHeaderId { get; set; }
        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Loan No Cannot Be Empty!")]
        public string LoanNo { get; set; }
        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Borrower Name Cannot Be Empty!")]
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public List<ReqLoanBookDetailObj> Books { get; set; }
    }
}
