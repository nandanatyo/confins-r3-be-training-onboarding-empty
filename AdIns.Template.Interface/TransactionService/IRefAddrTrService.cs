
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddrTrService
    {
        Task AddEditRefAddr(ReqAddEditRefAddrObj res);
        Task DeleteRefAddr(ReqByIdObj res);
    }
}
