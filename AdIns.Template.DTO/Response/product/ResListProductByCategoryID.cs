using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.product
{
    public class ResListProductByCategoryID : BaseResponseObj
    {
        public List<ResProductObj> ListProductByCategoryIdObj { get; set; }
    }
}
