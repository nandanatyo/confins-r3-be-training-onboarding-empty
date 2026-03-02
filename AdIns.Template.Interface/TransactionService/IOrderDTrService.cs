using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OrderD;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderDTrService
    {
        Task<OrderD> AddOrderD(ReqOrderDObj req);
    }
}
