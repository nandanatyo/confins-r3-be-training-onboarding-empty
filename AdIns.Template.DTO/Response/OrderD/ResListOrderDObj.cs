using AdIns.DataModel.Base;

using AdIns.Template.DTO.Response.CustomObj;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.OrderD

{

    public class ResListOrderDObj : BaseResponseObj

    {

        public long CustId { get; set; }

        public string CustName { get; set; }

        public string IdNo { get; set; }

        public string OrderNo { get; set; }

        public DateTime OrderDt { get; set; }

        public long OrderHId { get; set; }

        public decimal TotalAmount { get; set; }

        public List<OrderDObj> ListOrderDObj { get; set; }

    }

}

