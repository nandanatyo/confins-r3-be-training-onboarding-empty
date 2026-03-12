using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.OrderD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOrderHTrObService
    {
        Task<OrderH> GetById(long orderHId);
        Task<OrderH> GetByIdWithDetails(long orderHId);
        Task<List<OrderH>> GetByCustId(long custId);
    }
}
