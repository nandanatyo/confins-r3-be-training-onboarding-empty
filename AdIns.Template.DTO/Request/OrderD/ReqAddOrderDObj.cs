using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddOrderDObj : BaseRequestObj
    {
        public string ProductCode { get; set; }
        public int Qty { get; set; }
        public decimal Subtotal { get; set; }
        public string notes { get; set; }

    }
}
