using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderDTrService
    {
        Task AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj request);
        Task<OrderH> AddOrderAndProduct(ReqAddOrderAndProductObj request);
        Task EditOrderAndProduct(ReqAddOrderAndProductObj request);
        Task UpdateOrderNotesAndStat(ReqUpdateOrderNotesAndStatObj req);
        Task UpdateOrderNotesAndStatRFA(ReqByIdObj req);
        Task AddFoodItems(ReqOrderFoodObj req);
        Task AddDrinkItems(ReqOrderDrinkObj req);
    }
}
