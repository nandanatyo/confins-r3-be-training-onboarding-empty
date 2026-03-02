using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order.OrderD
{
    public class ResOrderDObj : BaseResponseObj
    {
        public ResProductObj Product { get; set; }
        public int Qty { get; set; }
        public decimal Subtotal { get; set; }
        public string Notes { get; set; }
    }
}
