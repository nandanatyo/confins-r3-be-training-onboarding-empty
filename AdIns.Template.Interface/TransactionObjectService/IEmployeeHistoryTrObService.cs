using AdIns.Template.DTO.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IEmployeeHistoryTrObService
    {
        Task<int?> GetLastUpdateSeq(ReqByIdObj req);
    }
}
