using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.OrderD
{
	public class ResOrderDObj
    {
		public long OrderHId { get; set; }
		public long ProductId { get; set; }
		public long Qty { get; set; }
		public decimal Subtotal { get; set; }
		public string Notes { get; set; }
    }
}

