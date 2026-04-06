using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.PaymentAllocation
{
    public class ReqAddEditPaymentAllocationObj : BaseRequestObj
    {
        public long? RefPaymentAllocId { get; set; }
        public string PaymentAllocCode { get; set; }
        public string PaymentAllocName { get; set; }
        public string? BaseCoa { get; set; }
        public char IsPaymentReceive { get; set; }
        public char IsPettyCash { get; set; }
        public char IsActive { get; set; }
    }
}
