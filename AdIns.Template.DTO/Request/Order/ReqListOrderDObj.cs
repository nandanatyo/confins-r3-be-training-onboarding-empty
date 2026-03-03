using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqListOrderDObj : BaseRequestObj
    {
        public List<ReqOrderDObj> ListOrderD { get; set; }
    }
}
