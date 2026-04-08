using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOfficeBankAccountTrObService
    {
        Task<OfficeBankAcc> GetOfficeBankAccEntById(ReqByIdObj reqByIdObj);
        Task<ResEditOfficeBankAccObj> GetEditOfficeBankAccObjById (ReqByIdObj reqByIdObj);
        Task<ResListOfficeBankAccountTypeObj> GetAllOfficeBankAccountType();
    }
}
