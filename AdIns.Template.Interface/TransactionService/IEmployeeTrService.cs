using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Employee;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task<ResEmployeeObj> AddEmployee(ReqAddEmployeeObj req);
        Task<ResEmployeeObj> EditEmployee(ReqEditEmployeeObj req);

        Task ResignEmployee(string employeeNo);
    }
}