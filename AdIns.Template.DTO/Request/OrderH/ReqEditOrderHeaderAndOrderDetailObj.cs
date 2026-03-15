using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.OrderD;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqEditOrderHeaderAndOrderDetailObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "CustId cannot be empty")]
        public long CustId { get; set; }
        public string OrderNo { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDt { get; set; }
        public List<ReqOrderDObj> ListOrderDObj { get; set; }
    }
}
