using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderH
{
    public class ReqAddOrderHObj : BaseRequestObj
    {

        public string OrderNo { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        
        public long CustId { get; set; }
    }
}
