using AdIns.Template.DataModel.Entities;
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
        Task<Employee> GetEmployeeByEmployeeCode(ReqByCodeObj request);
        Task<Employee> GetEmployeeByKtpNo(ReqByKtpNoObj request);
        Task<ResEmployeeObj> GetEmployeeByEmployeeCodeDisplay(ReqByCodeObj request);
        Task<List<ResEmployeeObj>> GetAllEmployees();
    }
}
