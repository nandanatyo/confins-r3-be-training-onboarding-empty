using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.CustomObj;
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
        Task<decimal> CalculateSubtotal(long productId, int quantity);
        Task<string> GenerateOrderNumber();
        Task<OrderH> GetOrderHById(long id);
        Task<ResOrderDListObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
        Task<List<OrderD>> GetListOrderDByOrderHId(long orderHId);
        Task<OrderH> GetOrderHByOrderNo(string orderNo);
    }
}
