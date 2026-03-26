using AdIns.Template.DataModel.Entities;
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
        Task<ResAllOfficeObj> GetOfficeWithMainBranch(ReqByBoolObj req);

        Task<ResAllOfficeObj> GetOfficeByOfficeParentCode(ReqByCodeObj req);
        Task<ResAllOfficeObj> GetAllOffice();
    }
}
