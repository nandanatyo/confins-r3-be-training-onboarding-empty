using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.PaymentAllocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefPaymentAllocationTrObService
    {
        Task<RefPaymentAlloc> GetRefPaymentAllocEntById(ReqByIdObj reqByIdObj);
        Task<ResEditRefPaymentAllocationObj> GetResEditRefPaymentAllocationObjById(ReqByIdObj reqByIdObj);
    }
}
