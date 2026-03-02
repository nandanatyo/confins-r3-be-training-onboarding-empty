using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Shipping
{
    public class ReqListShippingObj : BaseRequestObj
    {
        public List<ReqAddShippingObj> ListShipping {  get; set; }
    }
}
