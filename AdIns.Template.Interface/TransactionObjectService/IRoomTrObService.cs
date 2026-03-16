using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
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
        Task<ResRoomObj> GetRoomById(ReqByIdObj req);
        Task<ResRoomObj> GetRoomByCode(ReqByCodeObj req);
        Task<ResListRoomObj> GetFreeConnectedRoom();
        Task<List<ResRoomObj>> GetAllRoom();
        Task<ResRoomObj> GetRoomById(long roomId);
        Task<Room> GetById(long roomId);
        Task<Room> GetByRoomNumber(string roomNumber);
        Task<int> CountConnections(long roomId, long? excludeRoomId = null);
        Task<bool> HasActiveReservation(long roomId);
        Task<bool> HasOverlappingReservation(long roomId, DateTime checkIn, DateTime checkOut, long? excludeReservationId = null);
        Task<List<ResRoomObj>> GetAllAVRoom();

    }
}
