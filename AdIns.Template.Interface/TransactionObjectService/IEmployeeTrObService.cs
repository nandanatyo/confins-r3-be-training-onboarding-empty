using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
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
        Task<Employee> GetEmployeeEntById(ReqByIdObj request);
        Task<ResEmployeeObj> GetEmployeeDataById (ReqByIdObj request);
        Task ValidateEditEmployee(ReqAddEditEmployeeObj request, long? employeeId);
    }
}
