using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResOrderDListObj : BaseResponseObj
    {
        public List<ResOrderDObj> ListOrderD { get; set; }
    }
}
