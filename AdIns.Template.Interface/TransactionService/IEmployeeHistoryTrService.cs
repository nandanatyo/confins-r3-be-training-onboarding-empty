using AdIns.Template.DTO.Request.EmployeeHistory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IEmployeeHistoryTrService
    {
        Task AddEmployeeHistory(ReqEmployeeHistoryObj req);
    }
}
