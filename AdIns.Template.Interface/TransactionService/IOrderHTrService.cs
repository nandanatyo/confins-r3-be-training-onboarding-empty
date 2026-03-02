using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OrderH;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderHTrService
    {
        Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req);
    }
}
