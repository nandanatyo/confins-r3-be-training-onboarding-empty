using System;
using AdIns.Template.DataModel.Entities;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.General;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IOrderHTrObjService
	{
        Task<OrderH> GetOrderHByOrderNo(ReqByNameObj request);
        Task<OrderH> GetOrderHByOrderHId(ReqByIdObj request);
    }
}

