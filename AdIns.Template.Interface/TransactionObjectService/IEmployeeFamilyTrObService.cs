using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeFamilyTrObService
    {
        Task<ResEmployeeFamilyObj> GetEmployeeFamilyByEmployeeFamilyId(ReqByIdObj req);
        Task<ResListEmployeeFamilyObj> GetEmployeeFamiliesByEmployeeId(ReqByIdObj req);
        Task<ResListEmployeeFamilyObj> GetEmployeeFamiliesByEmployeeCode(ReqByCodeObj req);
    }
}
