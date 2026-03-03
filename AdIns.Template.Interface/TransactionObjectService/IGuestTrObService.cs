using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IGuestTrObService
    {
        Task<Guest> GetGuestByIdNo(ReqByCodeObj req);
        Task<Guest> GetGuestById(ReqByIdObj req);

    }
}
