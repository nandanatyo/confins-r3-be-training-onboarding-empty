using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Order.OrderH;
using AdIns.Template.DTO.Request.RefAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderTrService
    {
        Task<OrderH> AddEditOrderHAndOrderD(ReqAddEditOrderHAndOrderDObj req);
    }
}
