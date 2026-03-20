using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.loanheader
{
    public class ReqDeleteLoanObj
    {
        [Required]
        public long LoanHeaderId { get; set; }
    }
}
