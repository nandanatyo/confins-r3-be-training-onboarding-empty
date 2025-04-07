using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.General;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class ProductOrderObj
    {
        public string ProductName { get; set; }
        public string Qty { get; set; }
        public LookupObj LookupProductName { get; set; }
    }
}
