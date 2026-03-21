using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Loan
{
    public class ResLoanObj : BaseResponseObj
    {
        public long loan_header_id { get; set; }
        public string loan_no { get; set; }
        public string borrower_name { get; set; }
        public DateTime loan_date { get; set; }
        public DateTime loan_due_date { get; set; }
        public DateTime? return_date { get; set; }
        public string status { get; set; }
        public int? fine_amount { get; set; }

        public List<ResLoanDetailObj> details { get; set; }
    }

}
