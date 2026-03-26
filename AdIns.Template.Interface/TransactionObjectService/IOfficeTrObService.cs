using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<Office> GetOfficeByOfficeId(ReqByIdObj req);
        Task<Office> GetOfficeByOfficeCode(ReqByCodeObj req);
        Task<ResOfficeObj> GetOfficeDetailsByOfficeId(ReqByIdObj req);
        Task<ResListOfficeObj> GetMemberOfficeByOfficeId(ReqByIdObj req);
        Task<ResListOfficeObj> GetAllMainBranch();
    }
}
