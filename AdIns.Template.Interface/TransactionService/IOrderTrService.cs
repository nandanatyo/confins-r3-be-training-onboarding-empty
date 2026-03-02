using AdIns.Template.DTO.Request.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOrderTrService
    {
        Task NewOrder(ReqAddOrder request);
    }
}
