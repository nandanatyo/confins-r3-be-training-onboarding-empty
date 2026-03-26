using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Res.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeTrService
    {
        Task <Employee> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndListEmployeeFamilyObj req);
        Task<Employee> EditEmployeeAndEmployeeFamily(ReqEditEmployeeAndListEmployeeFamilyObj req);
        Task ResignEmployee(string employeeCode);
    }
}
