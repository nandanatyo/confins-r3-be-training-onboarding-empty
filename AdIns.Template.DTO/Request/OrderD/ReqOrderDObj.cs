using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class ReqOrderDObj : BaseRequestObj
    {
        public long OrderDId { get; set; }
        public long OrderHId { get; set; }
        public long ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public decimal Price { get; set; }
        public int Qty { get; set; }
        public decimal Subtotal { get; set; }
        public string Notes { get; set; }
    }
}
