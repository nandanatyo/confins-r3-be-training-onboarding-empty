using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.product
{
    public class ResProductListObj : BaseResponseObj
    {
        public List<ResProductObj> ListProductObj { get; set; }
    }
}
