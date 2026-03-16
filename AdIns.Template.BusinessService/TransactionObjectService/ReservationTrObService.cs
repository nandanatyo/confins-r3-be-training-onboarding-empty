using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;

        public ReservationTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<ResReservationObj> GetReservationById(ReqByIdObj req)
        {
            var reservation = await context.Reservation
                .Include(x => x.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(x => x.Guest)
                .Include(x => x.RoomServices)
                .FirstOrDefaultAsync(x => x.ReservationId == req.Id);

            if (reservation == null)
                return null;

            int nights = (reservation.CheckOutDt - reservation.CheckInDt).Days;

            decimal roomTotal = nights * reservation.Room.PricePerNight;
            decimal serviceTotal = reservation.RoomServices.Sum(x => x.ServicePrice);

            return new ResReservationObj
            {
                ReservationId = reservation.ReservationId,
                ReservationNo = reservation.ReservationIdNo,

                GuestId = reservation.GuestId,
                GuestName = reservation.Guest?.FullName,

                RoomId = reservation.RoomId,
                RoomNumber = reservation.Room?.RoomNumber,

                CheckInDt = reservation.CheckInDt,
                CheckOutDt = reservation.CheckOutDt,

                TotalNights = nights,
                RoomPricePerNight = reservation.Room.PricePerNight,
                RoomTotal = roomTotal,
                ServiceTotal = serviceTotal,
                TotalPrice = reservation.TotalPrice,

                Services = reservation.RoomServices.Select(x => new ResRoomServiceObj
                {
                    RoomServiceId = x.ServiceId,
                    ServiceDescr = x.ServiceDescr,
                    ServicePrice = x.ServicePrice,
                    ServiceDt = x.ServiceDt
                }).ToList()
            };
        }
    }
}