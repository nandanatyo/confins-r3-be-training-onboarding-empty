using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Guest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IGuestTrObService
    {
        Task<Guest> GetGuestByGuestId(ReqByIdObj request);
        Task<ResGuestObj> GetGuestByGuestIdDisplay(ReqByIdObj request);
        Task<Guest> GetGuestByIdNo(ReqByIdNoObj request);
    }
}
