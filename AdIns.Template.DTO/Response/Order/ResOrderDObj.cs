using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResOrderDObj
    {
        public long orderId { get; set; }
        public long productId { get; set; }
        public int qty { get; set; }
        public decimal subtotal { get; set; }
        public string notes { get; set; }
    }
}
