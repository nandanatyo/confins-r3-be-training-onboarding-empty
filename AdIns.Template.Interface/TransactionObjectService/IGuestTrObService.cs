using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    //lol
    public interface IGuestTrObService
    {
        Task<Guest> GetGuestByName(ReqByNameObj req);
        Task<ResGuestObj> GetGuestById(long guestId);
        Task<Guest> GetGuestByIdNo(ReqGetGuestByIdNo req);
        Task<ResGuestListObj> GetAllGuests();
        Task<ResGuestListObj> GetAllGuestsByReservation(ReqByNameObj req);
        Task<Guest> GetGuestDeleteByIdNo (ReqDeleteById req);
    }
}