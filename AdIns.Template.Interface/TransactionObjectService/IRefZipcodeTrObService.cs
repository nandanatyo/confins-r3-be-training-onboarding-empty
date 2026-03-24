using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Reference;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefZipcodeTrObService
    {
        Task<ResZipcodeDetailObj> GetZipcodeById(ReqByIdObj req);
        Task<ResZipcodeDetailObj> GetZipcodeByZipcode(ReqByCodeObj req);
    }
}
