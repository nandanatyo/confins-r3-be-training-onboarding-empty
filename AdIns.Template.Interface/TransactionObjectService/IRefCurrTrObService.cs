using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Response.RefCurr;
using AdIns.Template.DTO.Response.RefOffice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefCurrTrObService
    {
        Task<ResListRefCurrObj> GetAllRefCurrObj();
        Task<long> GetCurrIdByOfficeBankAccount(ReqByIdObj reqByIdObj);
    }
}
