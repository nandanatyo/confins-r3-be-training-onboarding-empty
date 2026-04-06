using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.PaymentAllocation
{
    public class ResEditRefPaymentAllocationObj :BaseResponseObj
    {
        public string PaymentAllocCode { get; set; }
        public string PaymentAllocName { get; set; }
        public string? BaseCoa { get; set; }
        public char IsPaymentReceive { get; set; }
        public char IsPettyCash { get; set; }
        public char IsActive { get; set; }
    }
}
