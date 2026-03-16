using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IGuestTrObService
    {
        Task<ResGuestObj> GetGuestObjById(ReqByIdObj req);
        Task<ResGuestObj> GetGuestByIdNo(ReqByIdNoObj req);
        Task<Guest> GetGuestByCustId(ReqByIdObj req);
        Task<Guest> GetById(long guestId);
        Task<Guest> GetByIdNo(string idNo);
        Task<bool> HasActiveReservation(long guestId);
    }
}
