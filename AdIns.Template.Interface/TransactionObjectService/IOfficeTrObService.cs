using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<ResOfficeObj> GetOfficeByOfficeId(ReqByIdObj req);
        Task<ResOfficeObj> GetOfficeByOfficeCode(ReqByCodeObj req);
        Task<ResListOfficeObj> GetOfficeWithMainBranch(ReqByBoolObj req);

        Task<ResListOfficeObj> GetOfficeByOfficeParentCode(ReqByCodeObj req);
        Task<ResListOfficeObj> GetAllOffice();
    }
}
