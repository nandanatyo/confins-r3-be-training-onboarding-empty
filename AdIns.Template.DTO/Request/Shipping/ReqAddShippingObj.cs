using System;
namespace AdIns.Template.DTO.Request.Shipping
{
	public class ReqAddShippingObj
	{
		public long OrderHId { get; set; }
		public DateTime ShippingDt { get; set; }
		public string ReceiveerName { get; set; }
		public string ShippingStat { get; set; }
    }
}

