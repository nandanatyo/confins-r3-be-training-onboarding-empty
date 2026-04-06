using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.OthTrx;
using AdIns.Template.DTO.Request.OthTrx;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IOthTrxTrService
    {
        Task<ResOthTrxObj> AddOtherTransaction(ReqAddOthTrxObj req);
    }
}
