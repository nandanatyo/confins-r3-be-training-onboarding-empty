using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderHTrObService
    {
        Task<OrderH> GetOrderHByOrderHId(long orderHId);
        Task<OrderH> GetOrderHByOrderHIdWithDetails(long orderHId);
        Task<List<OrderH>> GetOrderHByCustId(long custId);
    }
}
