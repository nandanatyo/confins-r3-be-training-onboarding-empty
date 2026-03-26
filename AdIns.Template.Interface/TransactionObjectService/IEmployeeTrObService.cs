using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<ResEmployeeObj> GetEmployeeByEmployeeCode(ReqByCodeObj req);
        Task<ResEmployeeObj> GetEmployeeByEmployeeId(ReqByIdObj req);
        Task<ResListEmployeeForOfficeObj> GetEmployeeByOfficeCode(ReqByCodeObj req);

        Task<ResListEmployeeForOfficeObj> GetEmployeeWithoutOfficeId(ReqByIdObj req);
        Task<ResAllEmployeeObj> GetAllEmployee();
    }
}
