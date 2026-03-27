using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.employeehistory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<Employee> GetEmployeeByEmployeeId(ReqByIdObj req);
        Task<Employee> GetEmployeeByEmployeeName(ReqByNameObj req);
        Task<Employee> GetEmployeeByEmployeeCode(ReqByCodeObj req);
        Task<ResEmployeeObj> GetEmployeeDetailsByEmployeeId(ReqByIdObj req);
        Task<ResListEmployeeObj> GetEmployeeByOfficeId(ReqByIdObj req);
        Task SyncEmployeeTaxScheme(Employee emp);
        Task<EmployeeHistory> GetLastHistoryByEmployeeId(ReqByIdObj req);
    }
}
