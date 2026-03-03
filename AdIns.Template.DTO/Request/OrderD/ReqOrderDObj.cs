using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{

    public class ReqOrderDObj
    {
        public long ProductId { get; set; }
        public int Qty { get; set; }
        public string Notes { get; set; }
    }
}
