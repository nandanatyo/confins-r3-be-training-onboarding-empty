using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderDTrObService
    {
        Task<OrderD> GetOrder_DByOrder_DId(ReqByIdObj req);
        Task<ResListOrderDObj> GetListOrderDByCustId(ReqByIdObj req);
        Task<string> GenerateOrderNo();
        Task<ResGetOrderByOrderHId> GetOrderDetailsByOrderNo(ReqByCodeObj req);
        Task<ResOrderFoodListObj> GetFoodItems(List<ReqOrderConsumablesObj> req);
        Task<ResOrderDrinkListObj> GetDrinkItems(List<ReqOrderConsumablesObj> req);
    }
}
