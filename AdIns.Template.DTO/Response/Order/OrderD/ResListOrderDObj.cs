using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order.OrderD
{
    public class ResListOrderDObj
    {
        public long OrderHId { get; set; }
        public long CustId { get; set; }
        public string IdNo { get; set; }
        public string OrderNo { get; set; }
        public DateTime OrderDt { get; set; }
        public decimal TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public List<OrderDObj> ListOrderDObj;
    }
}
