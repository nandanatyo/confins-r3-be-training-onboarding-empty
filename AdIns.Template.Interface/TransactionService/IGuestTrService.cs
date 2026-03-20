using AdIns.Template.DTO.Request.Generic;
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
        Task AddAndEditGuest(ReqAddAndEditGuestObj req);
        Task DeleteGuest(ReqDeleteGetGuestById req);
    }
}
