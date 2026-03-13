using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order.OrderD
{
    public class ReqOrderDObj : BaseRequestObj
    {
        public string ProductCode { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }
        public string Notes { get; set; }
    }
}
