using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeTrObService
    {
        Task<Employee> GetEmployeeByEmployeeId(ReqByIdObj req);
        Task<Employee> GetEmployeeByEmployeeName(ReqByNameObj req);
    }
}
