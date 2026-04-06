using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.PaymentAllocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefPaymentAllocationTrService
    {
        Task<RefPaymentAlloc> AddEditPaymentAllocation(ReqAddEditPaymentAllocationObj request);
    }
}
