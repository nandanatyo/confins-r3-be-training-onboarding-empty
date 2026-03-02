using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqListOrderDObj : BaseRequestObj
    {
        public List<ReqOrderDObj> ListOrderD { get; set; }
    }
}
