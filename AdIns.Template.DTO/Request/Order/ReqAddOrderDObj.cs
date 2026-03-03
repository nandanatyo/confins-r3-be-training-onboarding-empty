using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqAddOrderDObj
    {
        public string ProductCode { get; set; }
        public int Qty { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal SubTotal {  get; set; }
        public List<ReqAddOrderDObj> ListAddOrderDObj { get; set; } = new List<ReqAddOrderDObj>();
    }
}
