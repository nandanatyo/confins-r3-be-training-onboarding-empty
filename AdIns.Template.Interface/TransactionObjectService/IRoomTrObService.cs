using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Room;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomById(ReqByIdObj reqId);
        Task<Room> GetRoomByNumber(ReqByNumberObj req);
        Task<Room> GetById(long roomId);
        Task<ResRoomListObj> GetAllRooms();
        Task<bool> HasOverlappingReservation(long roomId, DateTime checkIn, DateTime checkOut, long? excludeReservationId = null);
    }
}
