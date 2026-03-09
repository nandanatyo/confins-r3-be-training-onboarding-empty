using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqAddOrderDObj : BaseRequestObj
    {
        public string ProductCode { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public string Notes { get; set; }



    }
}
