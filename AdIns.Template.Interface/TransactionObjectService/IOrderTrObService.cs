using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderTrObService
    {
        Task<ResOrderHListObj> GetListOrderHByCustId(ReqByIdObj request);
        Task<ResOrderHObj> GetOrderHByNo(ReqByCodeObj request);
        Task<OrderH> GetOrderHByCode(ReqByCodeObj request);
        Task<ResOrderDListObj> GetOrderDByHNo(ReqByCodeObj request);
    }
}
