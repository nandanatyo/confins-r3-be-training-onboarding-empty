using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.EmployeeHistory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeHistoryTrObService
    {
        Task<ResEmployeeHistoryObj> GetEmployeeHistoryByEmployeeHistoryId(ReqByIdObj req);
        Task<ResListEmployeeHistoryObj> GetAllEmployeeHistory();
        Task<ResListEmployeeHistoryObj> GetAllEmployeeHistoryByEmployeeCode(ReqByCodeObj req);
    }
}
