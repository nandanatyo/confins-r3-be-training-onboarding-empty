using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task AddEditEmployee(ReqAddEditEmployeeObj request);
        Task ResignEmployee(ReqByIdObj request);
        Task AddEmployeeHistory(Employee employee);
    }
}
