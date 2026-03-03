using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.DTO.Response.Room;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IGuestTrObService
    {
        Task<Guest> GetGuest(ReqByIdObj req);
        Task<ResListGuestObj> GetAllGuests();
        Task<Guest> GetGuestByIdNo(string IdNo);
    }
}
