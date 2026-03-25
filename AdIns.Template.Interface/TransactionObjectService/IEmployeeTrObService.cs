using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<string> GenerateEmployeeCode();
        Task<ResEmployeeObj> GetByEmployeeCode(ReqByCodeObj req);
        Task<ResEmployeeListObj> GetAll();

        Task<ResEmployeeObj> GetByEmployeeId(ReqByIdObj req);

    }
}