using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.OrderD;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderDTrObService
    {
        Task<OrderD> GetOrderDById(ReqByIdObj req);
        Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
    }
}
