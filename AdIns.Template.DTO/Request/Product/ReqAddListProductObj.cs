using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqAddListProductObj : BaseRequestObj
    {
        public List<ProductObj> ListProducts { get; set; }
    }
}
