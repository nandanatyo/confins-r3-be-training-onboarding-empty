using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.OthTrx
{
    public class ReqAddOthTrxObj : BaseRequestObj
    {
        public string TransactionType { get; set; }
        public string WayOfPayment { get; set; }
        public long OfficeBankAccountId { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime ValueDate { get; set; }
        public string ReferenceNo { get; set; }
        
        [AllowNull]
        public string? Notes { get; set; }

        public List<ReqTransactionDetailObj> TrxDets { get; set; }
    }
}
