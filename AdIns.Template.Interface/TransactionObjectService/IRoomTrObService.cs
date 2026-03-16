using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomByRoomNumber(ReqByNumberObj request);
        Task<Room> GetRoomByRoomId(ReqByIdObj request);
        Task<ResRoomRoomTypeObj> GetRoomDisplayByRoomId(ReqByIdObj request);
        Task<ResRoomRoomTypeObj> GetRoomDisplayByRoomNumber(ReqByNumberObj request);
        Task<ResListRoomObj> GetAllRoom();
        Task<ResListRoomObj> GetAllAvailableConnectedRoom();
        Task<ResListRoomObj> GetAllAvailableRooms();
        Task<ResListRoomObj> GetCurrentConnectedRoom(ReqByIdOptionalObj request);
        Task<ResRoomRoomTypeObj> GetRoomByConnectedRoomId(ReqByIdObj request);
    }
}
