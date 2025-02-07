using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqAddOrderAndProductObj : BaseRequestObj
    {
        public List<ReqAddOrderObj> ListAddOrderObj { get; set; }

        [AllowNull]
        public string OrderNo { get; set; }
        [AllowNull]
        public string IdNo { get; set; }
        [AllowNull]
        public DateTime OrderDt { get; set; }
    }
}
