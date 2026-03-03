using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderTrService
    {
        Task<OrderH> AddOrderHandOrderD(ReqAddOrderHAndOrderDObj req);
    }
}
