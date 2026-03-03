using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using System.Threading.Tasks;


namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetById(long roomId);
        Task<Room> GetByRoomNumber(string roomNumber);
        Task<int> CountConnections(long roomId, long? excludeRoomId = null);
        Task<bool> HasActiveReservation(long roomId);
        Task<bool> HasOverlappingReservation(long roomId, DateTime checkIn, DateTime checkOut, long? excludeReservationId = null);

    }
}
