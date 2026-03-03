using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OrderH;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IOrderHTrService
	{
		Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndListOrderDObj request);
	}
}

