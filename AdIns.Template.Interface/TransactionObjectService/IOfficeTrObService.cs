using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<ResOfficeObj> GetOfficeById(ReqGetByIdObj req);
        Task<ResOfficeWithEmployeesObj> GetOfficeWithEmployeesByCode(ReqGetOfficeByCodeObj req);

        Task<ResListOfficeObj> GetMainBranchOffices();
    }
}