using System;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Product
{
	public class ResProductObj: BaseResponseObj
	{
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public long Stock { get; set; }
		public decimal Price { get; set; }
		public long CategoryId { get; set; }
	}
}

