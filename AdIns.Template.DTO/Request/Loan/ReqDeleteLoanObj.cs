using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqDeleteLoanObj : BaseRequestObj
    {
        [Required]
        [StringLength(10)]
        public string LoanNo { get; set; }
    }
}
