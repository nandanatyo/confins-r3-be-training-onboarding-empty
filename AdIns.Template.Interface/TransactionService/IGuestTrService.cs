using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.guest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService
    {
        Task AddGuest(ReqAddGuestObj req);
        Task EditGuest(ReqEditGuestObj req);
        Task DeleteGuest(ReqDeleteGuestByIdNoObj req);
        Task DeleteGuestById(ReqByIdObj req);
        Task<Guest> GetGuestByGuestId(ReqByIdObj req);
    }
}
