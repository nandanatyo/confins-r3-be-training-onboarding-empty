using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService
    {
        Task<Guest> AddGuest(ReqAddEditGuestObj req);

        Task<Guest> EditGuest(ReqAddEditGuestObj req);

        Task<Guest> DeleteGuest(ReqAddEditGuestObj req);
    }
}
