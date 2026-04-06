using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.OthTrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OthTrx
{
    public class ResOthTrxObj : BaseResponseObj
    {
        public string TransactionType { get; set; }
        public string WayOfPayment { get; set; }
        public string OfficeBankAccount { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime ValueDate { get; set; }
        public string ReferenceNo { get; set; }
        public string Notes { get; set; }
        public decimal Total { get; set; }
        public List<TransactionDetailObj> TransactionDetails { get; set; }
    }
}
