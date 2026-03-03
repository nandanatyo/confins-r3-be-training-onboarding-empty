using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Guest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IGuestTrService
    {
        Task AddEditGuest(ReqAddEditGuestObj req);
        Task DeleteGuest(ReqDeleteGuestObj req);
    }
}
