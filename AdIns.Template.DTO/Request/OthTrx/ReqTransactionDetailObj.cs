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
    public class ReqTransactionDetailObj
    {
        public long PaymentAllocationId { get; set; }
        public decimal TransactionAmount { get; set; }
        public long OfficeId { get; set; }
        
        [AllowNull]
        public string? Description { get; set; }
    }
}
