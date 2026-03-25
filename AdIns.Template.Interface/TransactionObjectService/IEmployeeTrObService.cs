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
        Task<Employee> GetEmployeeByCode(ReqByCodeObj req);
        Task<Employee> GetEmployeeByName(ReqByNameObj req);
        Task<ResEmployeeObj> GetEmployeeAndEmployeFamilyByCode(ReqByCodeObj req);
        Task<ResListEmployeeObj> GetListEmployeeByOfficeCode(ReqByCodeObj req);
    }
}
