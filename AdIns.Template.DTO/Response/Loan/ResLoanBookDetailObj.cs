using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Loan
{
    public class ResLoanBookDetailObj : BaseRequestObj
    {
        public long BookId { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthorName { get; set; }
    }
}
