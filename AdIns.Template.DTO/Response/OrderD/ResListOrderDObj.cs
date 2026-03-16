using System;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Response.OrderD
{
    public class ResListOrderDObj
    {
        public string CustFullName { get; set; }

        public string OrderNo { get; set; }

        public string IdNo { get; set; }

        public DateTime OrderDt { get; set; }

        public List<OrderDObj> ListOrderD { get; set; }
    }
}