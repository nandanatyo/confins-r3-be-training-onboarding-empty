using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResOrderObj : BaseResponseObj
    {
        public long OrderHId { get; set; }
        public long CustId { get; set; }
        public string OrderNo { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        public List<OrderDObj> ListOrderD { get; set; }
    }
}
