using System;
using System.Collections.Generic;
using AdIns.Template.DTO.Response.Book;

public class ReqEditLoanObj
{
    public string LoanNo { get; set; }
    public string BorrowerName { get; set; }
    public DateTime? LoanDate { get; set; }
    public DateTime LoanDueDate { get; set; }

    public List<BookObj> BookIds { get; set; }
}