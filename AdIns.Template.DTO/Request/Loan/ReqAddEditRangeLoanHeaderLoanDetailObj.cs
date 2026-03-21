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
        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Loan Number cannot be more than {1} characters")]
        public string LoanNo { get; set; }


        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Borrower Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Borrower Name cannot be empty")]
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
