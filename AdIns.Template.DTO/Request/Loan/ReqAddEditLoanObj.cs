using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Book;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddEditLoanObj : BaseRequestObj
    {
        public string LoanNo { get; set; } = "";

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Borrower Name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Borrower Name cannot be empty")]
        public string BorrowerName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10, ErrorMessage = "Status cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Status cannot be empty")]
        public string Status { get; set; }

        [DataType(DataType.Date)]
        public DateTime? LoanDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? LoanDueDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

        [Required]
        public List<LoanBookObj> Loans { get; set; }
    }
}
