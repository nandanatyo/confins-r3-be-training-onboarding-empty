using AdIns.Core.Service;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTrService
    {
        Task AddAndEditRoom(ReqAddAndEditRoomObj req);
        Task DeleteRoom(ReqByNameObj req);
    }
}
