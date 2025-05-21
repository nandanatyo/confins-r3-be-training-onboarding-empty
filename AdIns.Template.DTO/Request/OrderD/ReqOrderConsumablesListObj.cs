using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqOrderConsumablesListObj : BaseRequestObj
    {
        public List<ReqOrderConsumablesObj> ConsumablesList { get; set; }
    }
}
