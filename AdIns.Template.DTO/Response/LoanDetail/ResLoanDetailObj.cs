using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.LoanDetail

{

    public class ResLoanDetailObj

    {

        public long LoanDetailId { get; set; }

        public long LoanHeaderId { get; set; }

        public long BookId { get; set; }

        public string BookAuthorName { get; set; }

        public string BookTitle { get; set; }

    }

}

