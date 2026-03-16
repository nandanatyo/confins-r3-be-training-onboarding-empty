using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OrderD;

namespace AdIns.Template.DTO.Request.OrderH
{
    public class ReqEditOrderAndProductObj
    {
        public string OrderNo { get; set; }

        public string IdNo { get; set; }

        public DateTime OrderDt { get; set; }

        public List<ReqEditOrderDObj> ListOrderD { get; set; }
    }
}
