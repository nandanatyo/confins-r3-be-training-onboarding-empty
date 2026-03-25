using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Office;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeTrObService
    {
        Task<ResOfficeWithEmployeeObj> GetOfficeWithEmployeeByCode(ReqByCodeObj req);
        Task<ResListOfficeMainBranchObj> GetOfficeMainBranchList();
        Task<Office> GetOfficeByCode(ReqByCodeObj req);
    }
}
