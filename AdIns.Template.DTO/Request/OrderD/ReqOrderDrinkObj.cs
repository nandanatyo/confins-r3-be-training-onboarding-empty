using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqOrderDrinkObj : BaseRequestObj
    {
        public string CustName { get; set; }
        public string OrderedDrink { get; set; }
    }
}
