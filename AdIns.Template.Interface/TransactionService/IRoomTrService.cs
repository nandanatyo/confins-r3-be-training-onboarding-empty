using AdIns.Template.DataModel.Entities;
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
        Task<Room> AddRoom(ReqAddEditRoomObj req);
        Task<Room> EditRoom(ReqAddEditRoomObj req);

        Task<Room> DeleteRoom(ReqAddEditRoomObj req);
    }
}
