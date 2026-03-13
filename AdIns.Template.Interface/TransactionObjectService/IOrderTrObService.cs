using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.Order;
using AdIns.Template.DTO.Response.Order.OrderD;
using AdIns.Template.DTO.Response.RefAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderTrObService
    {
        Task<OrderH> GetOrderHById(ReqByIdObj req);
        Task<OrderH> GetOrderHByOrderNo(ReqByCodeObj req);
        Task<List<OrderD>> GetListOrderDByOrderHId(ReqByIdObj req);
        Task<ResListOrderDObj> GetListOrderDByCustId(ReqByIdObj req);
        Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
    }
}
