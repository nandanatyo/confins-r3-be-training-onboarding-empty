using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqOrderHAndOrderDObj : BaseRequestObj
    {
        public int orderHId { get; set; }
        public int custId { get; set; }

        public string orderNo { get; set; }

        public decimal totalAmount { get; set; }

        public DateTime orderDate { get; set; }

        public List<ReqOrderDObj> ListOrderD { get; set; }


    }
}
