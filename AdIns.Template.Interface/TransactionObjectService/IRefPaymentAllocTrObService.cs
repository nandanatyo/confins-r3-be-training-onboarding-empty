using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.RefOffice;
using AdIns.Template.DTO.Response.RefPaymentAlloc;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefPaymentAllocTrObService
    {
        Task<RefPaymentAlloc> GetRefPaymentAllocEntByRefPaymentAllocId(ReqByIdObj req);
        Task<ResRefPaymentAllocObj> GetRefPaymentAllocObjByRefPaymentAllocId(ReqByIdObj req);
    }
}
