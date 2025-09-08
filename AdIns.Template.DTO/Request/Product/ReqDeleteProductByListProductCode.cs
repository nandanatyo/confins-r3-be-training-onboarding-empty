using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqDeleteProductByListProductCode : BaseRequestObj
    {
        public List<string> ListProductCodes { get; set; }
    }
}
