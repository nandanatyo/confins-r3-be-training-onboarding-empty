using AdIns.Template.DTO.Request.general;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.loan
{
    public class ReqAddLoanObj
    {
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public List<ReqBookObj> ListBook { get; set; }
    }
}
