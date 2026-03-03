using System;
using System.Collections.Generic;
using AdIns.Template.DTO.Request.OrderD;

namespace AdIns.Template.DTO.Request.OrderH
{
	public class ReqAddOrderHAndListOrderDObj
	{

		public long CustomerID { get; set; }
		public long TotalAmount { get; set; }
		public DateTime OrderDt { get; set; }

        public ReqListOrderDObj ListOrderD { get; set; }
	}
}

