using System;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.CustAddress
{
	public class ReqCustAddrObj
	{
		[Required(AllowEmptyStrings = false, ErrorMessage ="Customer ID cannot be empty!")]
		public long CustomerId { get; set; }
		public long RefAddressId { get; set; }
		[DataType(DataType.Text)]
		public string Address { get; set; }
	}
}

