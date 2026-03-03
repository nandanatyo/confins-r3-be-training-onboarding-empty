using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderH
{
    public class ResOrderHObj : BaseResponseObj
    {
        public long OrderId { get; set; }
        public string OrderNo { get; set; }
        public string TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        public long CustId { get; set; }

    }
}
