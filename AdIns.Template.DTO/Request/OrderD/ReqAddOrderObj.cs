using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddOrderObj
    {
        [AllowNull]
        public decimal TotalAmount { get; set; }
        [AllowNull]
        public string ProductCode { get; set; }
        [AllowNull]
        public int Qty { get; set; }
        [AllowNull]
        public decimal Subtotal { get; set; }
    }
}
