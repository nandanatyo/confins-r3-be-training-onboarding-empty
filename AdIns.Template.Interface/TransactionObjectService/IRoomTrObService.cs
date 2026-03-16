using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomByRoomNumber(string roomNumber);
        Task<Room> GetRoomByRoomId(long roomId);
        Task<bool> HasActiveReservation(long roomId);
        Task<bool> HasOverlappingReservation(long roomId, DateTime checkIn, DateTime checkOut, long? excludeReservationId = null);
    }
}
