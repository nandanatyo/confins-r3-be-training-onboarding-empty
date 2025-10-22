using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.OrderD;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Product
{
    public class ResAddOrderAndProductObj : BaseResponseObj
    {
        [AllowNull]
        public string OrderNo { get; set; }
        [AllowNull]
        public string IdNo { get; set; }
        [AllowNull]
        public DateTime OrderDt { get; set; }
        public List<ResAddOrderObj> ListAddOrderObj { get; set; }
    }
}
