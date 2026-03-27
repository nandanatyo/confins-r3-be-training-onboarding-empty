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
        Task <Employee> AddEditEmployee(ReqAddEditEmployeeObj req);
        Task AddEmployeeHistory(Employee employee, int updateSeq);
        Task<int> GetNextUpdateSeq(long employeeId);
    }
}
