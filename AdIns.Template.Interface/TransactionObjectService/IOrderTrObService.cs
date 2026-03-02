using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.Order;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderTrObService
    {
        Task<ResOrderHObj> GetOrderHById(ReqByIdObj request);
        Task<OrderH> getOrderHByOrderNo(ReqByOdrNo request);
    }
}
