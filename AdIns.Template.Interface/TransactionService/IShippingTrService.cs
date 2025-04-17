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
        Task AddShipping(ReqAddEditShippingObj request);
        Task DeleteShipping(ReqByShippingDtObj request);
    }
}
