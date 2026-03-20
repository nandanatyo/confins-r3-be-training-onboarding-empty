using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.LoanDetail
{
    public class ResLoanBookInfo
    {
        public long BookId { get; set; }
        public string BookTitle { get; set; }
        public int StockAvailable { get; set; }
    }
}
