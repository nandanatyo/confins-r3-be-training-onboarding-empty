using AdIns.Template.DTO.Request.Shipping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IShippingTrService
    {
        Task AddEditShipping(ReqAddEditShippingObj request);
        Task AddShipping(ReqAddShippingObj request);
        Task DeleteShipping(ReqByShippingDtObj request);
        Task AddOrderShipping(ReqAddShippingObj request);
        Task UpdateShippingStats(string stats);
        //Task AddShippingForBatch(ReqAddShippingObj request);
    }
}
