using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Req.Generic;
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
        Task<Employee> ResignEmployee(ReqByCodeObj req);
    }
}
