using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OthTrx
{
    public class ReqAddOthTrxDObj
    {
        public long RefPaymentAllocId { get; set; }
        public long RefOfficeId { get; set; }
        public decimal TrxAmt { get; set; }
        public string? TrxDescr { get; set; }
    }
}
