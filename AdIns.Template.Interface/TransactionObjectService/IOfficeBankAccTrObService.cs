using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeBankAccTrObService
    {
        Task<OfficeBankAcc> GetOfficeBankAccEntByOfficeBankAccId(ReqByIdObj req);
        Task<ResOfficeBankAccObj> GetOfficeBankAccObjByOfficeBankAccId(ReqByIdObj req);
        Task<ResListOfficeBankAccObj> GetOfficeBankAccDropdownByAccountType(ReqByCodeObj req);
    }
}
