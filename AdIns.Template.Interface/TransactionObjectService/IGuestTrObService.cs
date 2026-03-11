using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Guest;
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
        Task<Guest> GetGuestByName(ReqByNameObj req);
        Task<ResGuestObj> GetGuestById(ReqByIdObj req);
        Task<Guest> GetGuestByIdNo(ReqGetGuestByIdNo req);
        Task<Guest> GetGuestDeleteByIdNo (ReqDeleteByIdObj req);
        Task<ResGuestListObj> GetAllGuests();
        Task<ResGuestListObj> GetAllGuestsByReservation(ReqByNameObj req);
    }
}
