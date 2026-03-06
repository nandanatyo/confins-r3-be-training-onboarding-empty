using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<ResRoomWithTypeObj> GetRoomById(ReqByIdObj req);
        Task<int> CountConnectedRooms(ReqByIdObj req);
        Task<ResListRoomWithTypeObj> GetAllRoomsWithType();
        Task<ResListRoomTypeObj> GetAllRoomTypes();
    }
}
