using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.order;
using AdIns.Template.DTO.Response.order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderTrService
    {
        Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req);
        Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
        Task<OrderH> AddEditOrder(ReqAddOrderHAndOrderDObj req); 
    }
}
