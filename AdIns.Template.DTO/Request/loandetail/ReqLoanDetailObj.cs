using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.loandetail
{
    public class ReqLoanDetailObj
    {
        public long LoanHeaderId { get; set; }
        [Required]
        public long BookId { get; set; }

    }
}
