using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.RefPaymentAlloc;
using AdIns.Template.DTO.Request.RefPaymentAlloc;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefPaymentAllocTrService
    {
        Task<ResRefPaymentAllocObj> AddEditRefPaymentAlloc(ReqAddEditRefPaymentAllocObj req);
    }
}
