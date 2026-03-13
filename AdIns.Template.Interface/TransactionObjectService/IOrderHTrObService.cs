using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderHTrObService
    {
        Task<OrderH> GetOrderHById (ReqByIdObj reqId);
        Task<OrderH> GetOrderHByOrderNo(ReqByCodeObj req);
    }
}
