using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.LoanDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.LoanHeader
{
    public class ReqLoanHeaderObj : BaseRequestObj
    {
        public string BorrowerName { get; set; }
        public string Status { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public List<ReqLoanDetailObj> LoanDetails { get; set; }
    }
}
