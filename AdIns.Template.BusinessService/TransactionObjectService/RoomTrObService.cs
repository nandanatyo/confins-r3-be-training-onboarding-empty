using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomByRoomNumber(string roomNumber)
        {
            return await context.Room
                .FirstOrDefaultAsync(x => x.RoomNumber == roomNumber);
        }

        public async Task<Room> GetRoomByRoomId(long roomId)
        {
            return await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == roomId);
        }

        public async Task<bool> HasActiveReservation(long roomId)
        {
            var now = DateTime.Now;

            return await context.Reservation
                .AnyAsync(r =>
                    r.RoomId == roomId &&
                    r.CheckOutDt > now
                );
        }

        public async Task<bool> HasOverlappingReservation(
            long roomId,
            DateTime checkIn,
            DateTime checkOut,
            long? excludeReservationId = null)
        {
            return await context.Reservation
                .Where(r => r.RoomId == roomId)
                .Where(r => excludeReservationId == null || r.ReservationId != excludeReservationId)
                .AnyAsync(r =>
                    checkIn < r.CheckOutDt &&
                    checkOut > r.CheckInDt
                );
        }
    }
}