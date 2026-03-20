using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Req.LoanHeader
{
    public class ReqDeleteLoanHeaderRange : BaseRequestObj
    {
        public List<long> LoanHeaderIds { get; set; }
    }
}
