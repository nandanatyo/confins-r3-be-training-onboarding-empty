using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.RefBank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefBankTrService
    {
        Task AddEditRefBank(ReqAddEditRefBankObj req);
        Task DeleteRefBank(ReqByIdObj req);
    }
}
