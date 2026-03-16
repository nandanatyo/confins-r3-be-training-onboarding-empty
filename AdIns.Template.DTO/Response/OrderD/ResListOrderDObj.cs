using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderD
{
    public class ResListOrderDObj : BaseResponseObj
    {
        public long OrderHId { get; set; }
        public string IdNo { get; set; }
        public string CustFullName { get; set; }

        public DateTime OrderDt { get; set; }

        public string OrderNo { get; set; }
        public List<OrderDObj> ListOrderDObj { get; set; }
    }
}
