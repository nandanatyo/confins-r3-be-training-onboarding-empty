using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.order
{
    public class ReqAddOrderDObj
    {
        public string ProductCode { get; set; }
        public int Qty { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SubTotal {  get; set; }


    }
}
