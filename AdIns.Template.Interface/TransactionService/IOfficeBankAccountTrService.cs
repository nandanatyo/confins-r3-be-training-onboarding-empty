using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOfficeBankAccountTrService
    {
        Task<OfficeBankAcc> AddEditOfficeBankAcc(ReqAddEditOfficeBankAccObj request);
    }
}