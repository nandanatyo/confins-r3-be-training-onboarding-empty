using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderHTrObService
    {
        Task<OrderH> GetOrder_HByOrder_HId(ReqByIdObj req);
        Task<OrderH> GetOrder_HByOrder_No(ReqByOrderNoObj req);
    }
}
