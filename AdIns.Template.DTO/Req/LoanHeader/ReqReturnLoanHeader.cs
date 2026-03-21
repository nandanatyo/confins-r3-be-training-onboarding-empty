using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.LoanHeader
{
    public class ReqReturnLoanHeader : BaseRequestObj
    {
        public string LoanHeaderNo { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}
