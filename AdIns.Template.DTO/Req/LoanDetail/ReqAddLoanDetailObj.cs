using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.LoanDetail
{
    public class ReqAddLoanDetailObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "ID cannot be empty")]
        public long LoanHeaderId { get; set; }
        public long BookId { get; set; }

    }
}
