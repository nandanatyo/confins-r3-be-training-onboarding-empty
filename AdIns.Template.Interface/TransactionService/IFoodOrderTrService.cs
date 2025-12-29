using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.DTO.Response.FoodOrder;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IFoodOrderTrService
    {
        Task<ResAddFoodOrderObj> AddFoodOrderAsync(ReqAddFoodOrderObj requestDto);
        Task<ResAddFoodOrderObj> UpdateOrderStatusAsync(long foodOrderId);
        Task<ResAddFoodOrderObj> UpdateOrderStatusAsync(long foodOrderId, string statusName);
        Task<ResAddFoodOrderObj> UpdateIsPaidAsync(long foodOrderId);
    }


}
