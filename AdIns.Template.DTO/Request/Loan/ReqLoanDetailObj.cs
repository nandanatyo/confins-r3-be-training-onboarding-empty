using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqLoanDetailObj
    {
        [Required]
        public long BookId { get; set; }
        [Required]
        public long LoanHeaderId { get; set; }
    }
}
