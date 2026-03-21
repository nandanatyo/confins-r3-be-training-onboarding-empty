using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqLoanDetailObj
    {
        [Required(ErrorMessage = "Book Id cannot be empty")]
        public long BookId { get; set; }


        [Required(ErrorMessage = "Loan Header Id cannot be empty")]
        public long LoanHeaderId { get; set; }
    }
}
