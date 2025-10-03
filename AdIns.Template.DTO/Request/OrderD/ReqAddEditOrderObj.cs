using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Product;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddEditOrderObj : BaseRequestObj
    {
        [AllowNull]
        public string OrderNo { get; set; }
        [AllowNull]
        public string IdNo { get; set; }
        [AllowNull]
        public DateTime OrderDt { get; set; }
        [AllowNull]
        public string Notes { get; set; }
        public List<ReqProductOrderObj> ListProductOrderObj { get; set; }
    }
}
