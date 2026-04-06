using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.OthTrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OthTrx
{
    public class TransactionDetailObj
    {
        public string OfficeName { get; set; }
        public string Allocation { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
    }
}
