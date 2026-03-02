using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions.Numeric;
using NPOI.Util;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqOrderDObj
    {
        public long OrderDId { get; set; }
        public long OrderHId { get; set; }
        public long ProductId { get; set; }
        public string ProductCode { get; set; }
        public int Qty { get; set; }
        public decimal Subtotal { get; set; }
        [AllowNull]
        public string? Notes { get; set; }
    }
}
