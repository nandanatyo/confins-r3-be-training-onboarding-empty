using System;
namespace AdIns.Template.DTO.Request.OrderD
{
	public class ReqOrderDObj
	{
        public long ProductId { get; set; }
        public long Qty { get; set; }
        public decimal Subtotal { get; set; }
        public string Notes { get; set; }
    }
}

