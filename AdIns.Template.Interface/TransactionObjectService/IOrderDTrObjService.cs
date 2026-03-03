using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.OrderD;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IOrderDTrObjService
	{
        Task<OrderD> GetOrderDByProductId(ReqByIdObj request);
        Task<ResOrderDListObj> GetListOrderDByCustomerId(ReqByIdObj request);
    }
}

