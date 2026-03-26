using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task<ResEmployeeObj> AddEmployee(ReqAddEmployeeObj request);
        Task<ResEmployeeObj> EditEmployee(ReqEditEmployeeObj request);
        Task HandleEmployeeResign(ReqDeleteAttendanceObj request);
    }
}
