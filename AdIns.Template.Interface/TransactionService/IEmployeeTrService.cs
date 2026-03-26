using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Integration;
using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task<ResEmployeeObj> AddEditEmployee(ReqAddEditEmployeeObj req);
        Task Resign(ReqByCodeObj req);
        Task AddAttendance(ReqAddAttendanceObj req);
    }
}
