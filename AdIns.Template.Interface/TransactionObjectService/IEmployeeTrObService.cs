using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Office;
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
        Task<ResListEmployeeObj> GetAllEmployees();
        Task<ResListEmployeeByOfficeIdObj> GetEmployeeByOfficeId(ReqByIdObj req);
        Task<Employee> GetEmployeeByKtpNo(ReqByCodeObj req);
        Task<ResEmployeeObj> GetEmployeeDetailByEmployeeId(ReqByIdObj req);
        Task SyncEmployeeTaxScheme(Employee emp);
        Task<EmployeeHistory> GetLastHistoryByEmployeeId(ReqByIdObj req);
    }
}
