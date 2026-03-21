using AdIns.DataModel.Base;
using AdIns.Template.DTO.Req.LoanDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.LoanHeader
{
    public class ReqEditLoanHeader : BaseRequestObj
    {
        public long LoanHeaderId { get; set; }
        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public List<ReqLoanDetail> LoanBookDetails { get; set; }
    }
}
