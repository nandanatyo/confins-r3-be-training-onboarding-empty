using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Response.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeFamilyTrService 
    {
        Task<ResListEmployeeFamilyObj> AddListEmployeeFamily(ReqListEmployeeFamilyObj req);
    }
}
