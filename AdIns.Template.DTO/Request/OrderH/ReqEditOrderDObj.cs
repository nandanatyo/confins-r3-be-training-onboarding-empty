using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OrderD;

namespace AdIns.Template.DTO.Request.OrderH
{
    public class ReqEditOrderDObj
    {
        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public int Qty { get; set; }
    }
}