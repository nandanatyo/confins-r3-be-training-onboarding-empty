using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderTrObService
    {
        Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
    }
}
