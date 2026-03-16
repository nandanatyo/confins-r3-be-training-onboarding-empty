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
        Task<Guest> GetById(ReqByIdObj req);

        Task Insert(Guest room);

        Task Update(Guest room);

        Task Remove(Guest room);

        Task<bool> Exists(ReqByIdObj roomId);

        Task<bool> IdNoExists(ReqByCodeObj code);

        Task<bool> IdNoExists(ReqByCodeObj code, ReqByIdObj id);

        Task<ResGuestObj> GetGuestById(long id);

        Task<ResListGuestObj> GetAllGuest();

    }
}
