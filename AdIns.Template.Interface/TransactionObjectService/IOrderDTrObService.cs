using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.OrderD;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderDTrObService
    {
        Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
    }
}