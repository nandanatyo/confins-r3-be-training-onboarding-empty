using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(TemplateContext context)
        {
            this.context = context;
        }

        public async Task<Room> GetById(long roomId)
        {
            return await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == roomId);
        }

        public async Task<Room> GetByRoomNumber(string roomNumber)
        {
            return await context.Room
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RoomNumber == roomNumber);
        }

        public async Task<int> CountConnections(long roomId, long? excludeRoomId = null)
        {
            var query = context.Room.AsQueryable();

            if (excludeRoomId != null)
                query = query.Where(x => x.RoomId != excludeRoomId);

            int childCount = await query
                .CountAsync(x => x.ConnectedRoomId == roomId);

            int parentCount = await query
                .Where(x => x.RoomId == roomId && x.ConnectedRoomId != null)
                .CountAsync();

            return childCount + parentCount;
        }

        public async Task<bool> HasActiveReservation(long roomId)
        {
            return await context.Reservation.AnyAsync(x =>
                x.RoomId == roomId &&
                (x.CheckOutDt == null || x.CheckOutDt >= DateTime.Now));
        }

        public async Task<bool> HasOverlappingReservation(
            long roomId,
            DateTime checkIn,
            DateTime checkOut,
            long? excludeReservationId = null)
        {
            return await context.Reservation.AnyAsync(r =>
                r.RoomId == roomId &&
                (excludeReservationId == null || r.ReservationId != excludeReservationId) &&
                r.CheckInDt < checkOut &&
                r.CheckOutDt > checkIn
            );
        }
    }
}
