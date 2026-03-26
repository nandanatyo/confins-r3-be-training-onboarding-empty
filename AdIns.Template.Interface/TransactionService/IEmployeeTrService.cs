using AdIns.DataModel.Base;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task<Employee> AddEmployee(ReqAddEmployeeObj req);
        Task<Employee> UpdEmployee(ReqUpdEmployeeObj req);
        Task AddAttendance(ReqAttendanceObj req);
        Task<Employee> ResignEmployee(ReqByCodeObj req);
    }
}
