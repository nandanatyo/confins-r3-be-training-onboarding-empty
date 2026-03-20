using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Loan
{
    public class ResLoanHeaderWithBooksObj : BaseResponseObj
    {
        public string LoanNo { get; set; }
        public string BorrowerName { get; set; }
        public string Status { get; set; }
        public DateTime? LoanDate { get; set; }
        public DateTime? LoanDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public List<ResBookObj> LoanedBooks { get; set; } 
    }
}
