using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Product
{
    public class ReqCheckStockObj : BaseRequestObj
    {
        public string ProductCode { get; set; }
        [AllowNull]
        public int Qty { get; set; }
    }
}
