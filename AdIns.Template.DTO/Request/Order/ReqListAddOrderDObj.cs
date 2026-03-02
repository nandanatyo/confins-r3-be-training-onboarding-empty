using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqListAddOrderDObj : BaseRequestObj
    {
        public List<ReqAddOrderDObj> listOrderDObj {  get; set; }
    }
}
