using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.DTO.Response.OrderH;
using AdIns.Template.DTO.Response.RefAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderHTrObService
    {
        Task<ResOrderHObj> GetOrderHById(ReqByIdObj req);
        Task<ResOrderHListObj> GetAllOrderH();
        Task<string> GenerateOrderNo();
        Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req);
    }
}
