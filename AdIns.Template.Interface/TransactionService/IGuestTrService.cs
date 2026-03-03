using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService 
    {
        Task AddGuest(ReqAddEditGuestObj req);
        Task EditGuest(ReqAddEditGuestObj req);
        Task DeleteGuest(ReqDeleteGuestObj req);
    }
}
