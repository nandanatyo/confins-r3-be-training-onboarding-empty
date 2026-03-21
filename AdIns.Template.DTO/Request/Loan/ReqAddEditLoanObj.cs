using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Loan
{
    public class ReqAddEditLoanObj : BaseRequestObj 
    {
        public long? loan_header_id { get; set; }

        [Required]
        public string borrower_name { get; set; }

        public DateTime? loan_date { get; set; }

        [Required]
        public DateTime loan_due_date { get; set; }

        public List<ReqLoanDetailObj> details { get; set; }
    }
}
