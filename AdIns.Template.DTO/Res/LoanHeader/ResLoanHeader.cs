using AdIns.Template.DTO.Req.LoanDetail;
using AdIns.Template.DTO.Res.LoanDetail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.LoanHeader
{
    public class ResLoanHeader
    {
        public long LoanHeaderId { get; set; }

        public string LoanNo { get; set; }
        public string BorrowerName { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime LoanDueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; }
        public int FineAmount { get; set; }

        public List<ResLoanDetail> LoanDetails { get; set; }
    }
}
