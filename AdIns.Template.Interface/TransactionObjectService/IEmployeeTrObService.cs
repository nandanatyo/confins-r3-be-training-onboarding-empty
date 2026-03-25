using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<ResEmployeeObj> GetEmployeeObjByEmployeeCode(ReqByCodeObj req);
        Task<Employee> GetEmployeeByEmployeeKtpNo(ReqByCodeObj req);
        Task<Employee> GetEmployeeEntByEmployeeCode(ReqByCodeObj req);
        Task<ResListEmployeeOfficeViewObj> GetListEmployeeObjByOfficeCode(ReqByCodeObj req);
    }
}
