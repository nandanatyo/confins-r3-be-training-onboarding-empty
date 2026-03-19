using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Loan
{
public class ReqReturnLoanObj : BaseRequestObj
{
    [Required]
    public long LoanHeaderId { get; set; }

    [Required]
    public DateTime ReturnDate { get; set; }
}
}