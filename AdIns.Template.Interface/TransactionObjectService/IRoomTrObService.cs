using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.room;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomByRoomId (ReqByIdObj req);
        Task<Room> GetRoomByRoomNumber (ReqByNumberObj req);
        Task<ResListRoomObj> GetAllRooms();
        Task<Room> GetById(long roomId);
        Task<bool> HasOverlappingReservation(long roomId, DateTime checkIn, DateTime checkOut, long? excludeReservationId = null);
    }
}
