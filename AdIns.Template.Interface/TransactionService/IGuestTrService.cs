using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService
    {
        Task<ResGuestObj> AddGuest(ReqAddGuestObj request);
        Task<ResGuestObj> EditGuest(ReqEditGuestObj request);
        Task<ResGuestObj> EditGuestById(ReqEditGuestObj request);
        Task DeleteGuest(ReqByIdNoObj request);
        Task DeleteGuestById(ReqByIdObj request);
    }
}
