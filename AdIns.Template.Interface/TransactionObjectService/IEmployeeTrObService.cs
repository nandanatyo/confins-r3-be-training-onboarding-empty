using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<Employee> GetEmployeeById(ReqByIdObj req);
        Task<Employee> GetEmployeeByCode(ReqByCodeObj req);
        Task<ResListEmployeeObj> GetAllEmployees();
        Task<ResEmployeeObj> GetEmployeeByEmployeeCode(ReqByCodeObj req);
        Task<Employee> GetEmployeeByKtpNo(ReqByCodeObj req);
    }
}
