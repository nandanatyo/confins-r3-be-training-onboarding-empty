using AdIns.DataModel.Base;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;
 
namespace AdIns.Template.DTO.Response.order

{

    public class ResGetOrderByOrderHId : BaseResponseObj

    {

        public string OrderNo { get; set; }

        //public DateTime OrderDt { get; set; }

        public string CustFullName { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public int Qty { get; set; }

        //public decimal Subtotal { get; set; }

        //public decimal TotalAmount { get; set; }

    }

}

 