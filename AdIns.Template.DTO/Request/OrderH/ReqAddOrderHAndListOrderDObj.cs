using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{

    public class ReqAddOrderHAndListOrderDObj
    {
        public long CustId { get; set; }
        public string OrderNo { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }

        public List<ReqOrderDObj> OrderDetails { get; set; }
    }

}
