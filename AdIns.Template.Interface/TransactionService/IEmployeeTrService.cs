using AdIns.Template.DataModel.Entities;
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
        Task<Employee> AddEditEmployee(ReqAddEditEmployeeObj req);
        Task ResignEmployee(ReqResignEmployeeObj req);

        Task AddEmployeeHistory(Employee emp, int updateSeq);

        Task<int> GetNextUpdateSeq(long employeeId);
    }
}
