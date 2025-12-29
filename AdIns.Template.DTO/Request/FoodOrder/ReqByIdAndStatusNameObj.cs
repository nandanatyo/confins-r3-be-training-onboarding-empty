using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.FoodOrder
{
    public class ReqByIdAndStatusNameObj : BaseRequestObj
    {
        public string statusName { get; set; }
        public long id { get; set; }
    }
}
