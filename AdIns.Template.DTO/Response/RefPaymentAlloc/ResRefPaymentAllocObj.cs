using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefPaymentAlloc
{
    public class ResRefPaymentAllocObj : BaseResponseObj
    {
        public long RefPaymentAllocId { get; set; }
        public string PaymentAllocCode { get; set; }
        public string PaymentAllocationName { get; set; }
        public string BaseCoa { get; set; }
        public string IsPaymentReceive { get; set; }
        public string IsPettyCash { get; set; }
        public string IsActive { get; set; }
    }
}
