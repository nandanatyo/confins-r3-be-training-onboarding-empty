using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Generic;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task AddEditEmployee(ReqAddEditEmployeeObj request);
        Task ResignEmployeeByEmployeeCode(ReqByCodeObj request);
        Task AddAttendanceDirect(ReqAddAttendanceObj request);

    }
}
