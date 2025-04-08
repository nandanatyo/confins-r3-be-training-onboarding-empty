using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService
    {
        Task<Guest> AddNewGuest(ReqGuestObj request);
        Task EditGuest(ReqGuestObj request);
        Task DeleteGuest(ReqByIdObj request);
        Task<ResCheckGuestIdNumberObj> CheckGuestIdNumber(ReqGuestByIdNoObj req);
    }
}
