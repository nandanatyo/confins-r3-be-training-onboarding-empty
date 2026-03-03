using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Shipping;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IShippingTrService
	{
		Task AddShipping(ReqAddShippingObj request);
	}
}

