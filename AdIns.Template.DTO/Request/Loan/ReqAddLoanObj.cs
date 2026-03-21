using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddLoanObj : BaseRequestObj
    {
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public List<ReqLoanBookDetailObj> Books { get; set; }
    }
}
