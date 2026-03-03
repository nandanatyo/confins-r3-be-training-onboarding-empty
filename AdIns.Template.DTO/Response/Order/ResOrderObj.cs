using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Order
{
    public class ResOrderObj : BaseResponseObj
    {
        public int orderHId { get; set; }
        public int custId { get; set; }
        public string orderNo { get; set; }


        public decimal totalAmount { get; set; }

        public DateTime orderDate { get; set; }

        public List<ReqOrderDObj> ListOrderD { get; set; }

    }
}
