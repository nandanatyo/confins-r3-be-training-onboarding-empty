using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.Interface.TransactionObjectService;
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
        Task DeleteGuest(ReqDeleteGuestObj req);
        Task AddEditGuest(ReqAddEditGuestObj req);
        Task DeleteGuestByGuestId(ReqByIdObj req);
    }
}
