using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<List<ResEmployeeByOfficeIdObj>> GetAllEmployeeByOfficeId(ReqByIdObj req);

        Task<ResEmployeeDetailObj> GetEmployeeByEmployeeCode(ReqByCodeObj req);
    }
}
