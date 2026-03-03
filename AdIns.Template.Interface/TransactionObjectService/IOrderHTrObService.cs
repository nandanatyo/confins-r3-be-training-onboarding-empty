using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderHTrObService
    {
        Task<OrderH> GetOrderHByOrderNo(ReqByCodeObj req);
    }
}
