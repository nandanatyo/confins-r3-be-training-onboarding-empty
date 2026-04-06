using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Request.OthTrx;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IOthTrxTrObService
    {
        Task<ResOthTrxHObj> GetOthTrxHObjById(ReqByIdObj reqByIdObj);
    }
}
