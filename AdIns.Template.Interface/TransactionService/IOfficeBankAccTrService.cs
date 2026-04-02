using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.OfficeBankAcc;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeBankAccTrService
    {
        Task<ResOfficeBankAccObj> AddEditOfficeBankAcc(ReqAddEditOfficeBankAccObj req);
    }
}
