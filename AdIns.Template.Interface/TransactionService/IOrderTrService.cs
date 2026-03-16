using AdIns.Core.Service;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.OrderH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderTrService
    {
        Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHeaderAndOrderDetailObj request);

        Task<OrderH> EditOrderHAndOrderD(ReqEditOrderHeaderAndOrderDetailObj request);
    }
}
