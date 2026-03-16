using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTrService
    {
        Task<ResRoomObj> AddRoom(ReqAddRoomObj req);
        Task DeleteRoom(ReqByIdObj req);
        Task<ResRoomObj> UpdateRoom(ReqUpdateRoomObj req);

        //Task<ResRoomServiceObj> AddRoomService(ReqAddRoomServiceObj req);
    }
}
