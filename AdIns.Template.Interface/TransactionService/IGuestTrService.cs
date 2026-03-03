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
        Task AddGuest(ReqAddEditGuestObj req);
        Task<Guest> EditGuest(ReqAddEditGuestObj req);
        Task DeleteGuest(ReqByIdObj req);
    }
}
