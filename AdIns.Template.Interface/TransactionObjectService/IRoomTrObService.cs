using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Room;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<RoomType> GetRoomType(ReqByIdObj req);
        Task<ResListRoomTypeObj> GetAllRoomType();
        Task<Room> GetRoom(ReqByIdObj req);
        Task<ResListRoomObj> GetConnectedRooms(ReqByIdObj req);
    }
}
