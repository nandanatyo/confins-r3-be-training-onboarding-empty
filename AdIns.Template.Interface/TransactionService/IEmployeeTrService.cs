using AdIns.Template.DTO.request.employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task AddEditEmployee(ReqAddEditEmployeeObj req);
        Task DeleteEmployee(ReqDeleteEmployeeObj req);
    }
}
