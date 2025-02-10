using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderD
{
    public class ReqOrderDObj : BaseRequestObj
    {
        public long OrderDId { get; set; }
        public long OrderHId { get; set; }
        public long ProductId { get; set; }
        public int Qty { get; set; }
        public decimal Subtotal { get; set; }
        public string Notes { get; set; }
    }
}
