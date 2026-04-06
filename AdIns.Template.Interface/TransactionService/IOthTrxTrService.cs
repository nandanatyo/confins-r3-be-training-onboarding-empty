using AdIns.Template.DTO.Request.OthTrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOthTrxTrService
    {
        Task AddOthTrxH(ReqAddOthTrxHObj request);
        Task AddOthTrxD(ReqAddListOthTrxDObj request);
    }
}
