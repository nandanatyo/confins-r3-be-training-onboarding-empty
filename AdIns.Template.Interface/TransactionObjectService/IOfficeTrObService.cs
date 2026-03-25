using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Office;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<Office> GetOfficeEntByOfficeCode(ReqByCodeObj req);
        Task<Office> GetOfficeEntByOfficeId(ReqByIdObj req);
        Task<ResListBranchOfficeObj> GetListBranchObjByOfficeCode(ReqByCodeObj req);
        Task<ResOfficeObj> GetOfficeObjByOfficeCode(ReqByCodeObj req);
        Task<ResListMainOfficeObj> GetListMainBranchObj();
    }
}
