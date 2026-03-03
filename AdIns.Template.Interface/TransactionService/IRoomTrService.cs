using AdIns.Template.DTO.Request.General;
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
        Task AddRoom(ReqAddRoomObj request);
        Task UpdRoom(ReqUpdRoomObj request);
        Task DelRoom(ReqDelRoomObj request);
    }
}
