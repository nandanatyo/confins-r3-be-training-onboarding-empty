using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddLoanObj : BaseRequestObj
{
    [Required]
    public string BorrowerName { get; set; }

    [Required]
    public DateTime LoanDate { get; set; }

    [Required]
    public DateTime LoanDueDate { get; set; }

    [Required]
    public List<ReqLoanDetailObj> Details { get; set; }
}
}