using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTrService
    {
        Task AddRoomType(ReqAddRoomTypeObj req);
        Task AddRoom(ReqAddRoomObj req);
        Task EditRoom(ReqEditRoomObj req);
        Task DeleteRoom(ReqDeleteRoomObj req);
    }
}
