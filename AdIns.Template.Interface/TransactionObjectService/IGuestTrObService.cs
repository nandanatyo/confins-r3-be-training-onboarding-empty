using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.Guest;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IGuestTrObService
    {
        Task<Guest> GetGuestByIdNo(ReqByNameObj req);

        Task<ResGuestObj> GetGuestById(ReqByIdObj req);

        Task<ResGuestListObj> GetAllGuests();

        Task<ResGuestListObj> GetGuestByReservationIdNo(ReqByNameObj req);

        Task<Guest> testGetGuestById(ReqByIdObj req);

        Task<Guest> GetGuestByName(ReqByNameObj req);
    }
}
