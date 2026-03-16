using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.Common;
using AdIns.Template.Common.Exceptions;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IGuestTrObService iGuestTrObService;

        public ReservationTrService(
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor,
            IRoomTrObService iRoomTrObService,
            IGuestTrObService iGuestTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
            this.iGuestTrObService = iGuestTrObService;
        }

        private class PricingResult
        {
            public int Nights { get; set; }
            public decimal RoomTotal { get; set; }
            public decimal ServiceTotal { get; set; }
            public decimal GrandTotal { get; set; }
        }

        // ADD OR EDIT RESERVATION
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResReservationObj> AddAndEditReservation(ReqAddEditReservationObj req)
        {
            bool isEdit = req.ReservationId > 0;

            Reservation reservation;

            if (isEdit)
            {
                reservation = await context.Reservation
                    .Include(x => x.RoomServices)
                    .FirstOrDefaultAsync(x => x.ReservationId == req.ReservationId);

                if (reservation == null)
                    throw new BusinessException(ExceptionConstant.RESERVATION_NOT_FOUND);

                await ValidateReservationBasic(req);

                bool dateChanged =
                    reservation.CheckInDt != req.CheckInDt ||
                    reservation.CheckOutDt != req.CheckOutDt ||
                    reservation.RoomId != req.RoomId;

                if (dateChanged)
                {
                    bool overlap = await iRoomTrObService
                        .HasOverlappingReservation(
                            req.RoomId,
                            req.CheckInDt,
                            req.CheckOutDt,
                            req.ReservationId);

                    if (overlap)
                        throw new BusinessException(ExceptionConstant.ROOM_ALREADY_BOOKED);
                }
            }
            else
            {
                await ValidateReservation(req, null);

                string reservationNo = await GenerateReservationNo();

                reservation = new Reservation
                {
                    ReservationIdNo = reservationNo,
                    RoomServices = new List<RoomService>()
                };

                await repository.AddAsync(reservation);
            }

            var room = await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new BusinessException(ExceptionConstant.ROOM_NOT_FOUND);

            var pricing = CalculateTotal(
                req.CheckInDt,
                req.CheckOutDt,
                room.PricePerNight,
                req.Services);

            if (Math.Abs(req.TotalPrice - pricing.GrandTotal) > 0.01m)
                throw new BusinessException(ExceptionConstant.TOTAL_PRICE_MISMATCH);

            reservation.GuestId = req.GuestId;
            reservation.RoomId = req.RoomId;
            reservation.CheckInDt = req.CheckInDt;
            reservation.CheckOutDt = req.CheckOutDt;
            reservation.TotalPrice = pricing.GrandTotal;

            if (isEdit)
                context.RoomService.RemoveRange(reservation.RoomServices);

            if (req.Services != null && req.Services.Any())
            {
                foreach (var s in req.Services)
                {
                    reservation.RoomServices.Add(new RoomService
                    {
                        ServiceDescr = s.ServiceDescr,
                        ServicePrice = s.ServicePrice,
                        ServiceDt = s.ServiceDt
                    });
                }
            }

            await repository.SaveChangesAsync();

            return await MapToResponse(reservation.ReservationId);
        }

        // DELETE RESERVATION
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteReservation(long reservationId)
        {
            var reservation = await context.Reservation
                .Include(x => x.RoomServices)
                .Include(x => x.Payments)
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId);

            if (reservation == null)
                throw new Exception("Reservation not found");

            if (reservation.Payments != null)
                throw new BusinessException(ExceptionConstant.RESERVATION_HAS_PAYMENT);

            if (reservation.CheckInDt <= DateTime.Now)
                throw new BusinessException(ExceptionConstant.RESERVATION_ALREADY_STARTED);

            if (reservation.RoomServices != null && reservation.RoomServices.Any())
                context.RoomService.RemoveRange(reservation.RoomServices);

            context.Reservation.Remove(reservation);

            await repository.SaveChangesAsync();
        }

        // VALIDATION
        private async Task ValidateReservation(
            ReqAddEditReservationObj req,
            long? editingId)
        {
            if (req.CheckOutDt <= req.CheckInDt)
                throw new BusinessException(ExceptionConstant.INVALID_DATE);

            var guest = await iGuestTrObService.GetGuestById(req.GuestId);
            if (guest == null)
                throw new BusinessException(ExceptionConstant.GUEST_NOT_FOUND);

            var room = await iRoomTrObService.GetRoomByRoomId(req.RoomId);
            if (room == null)
                throw new BusinessException(ExceptionConstant.ROOM_NOT_FOUND);

            if (room.RoomStat != "AV")
                throw new BusinessException(ExceptionConstant.ROOM_NOT_AVAILABLE);

            bool overlap = await iRoomTrObService
                .HasOverlappingReservation(
                    req.RoomId,
                    req.CheckInDt,
                    req.CheckOutDt,
                    editingId);

            if (overlap)
                throw new BusinessException(ExceptionConstant.ROOM_ALREADY_BOOKED);
        }

        private async Task ValidateReservationBasic(ReqAddEditReservationObj req)
        {
            if (req.CheckOutDt <= req.CheckInDt)
                throw new BusinessException(ExceptionConstant.INVALID_DATE);

            var guest = await iGuestTrObService.GetGuestById(req.GuestId);
            if (guest == null)
                throw new BusinessException(ExceptionConstant.GUEST_NOT_FOUND);

            var room = await iRoomTrObService.GetRoomByRoomId(req.RoomId);
            if (room == null)
                throw new BusinessException(ExceptionConstant.ROOM_NOT_FOUND);

            if (room.RoomStat != "AV")
                throw new BusinessException(ExceptionConstant.ROOM_NOT_AVAILABLE);
        }

        // GENERATE RESERVATION NUMBER
        private async Task<string> GenerateReservationNo()
        {
            const string prefix = "RSV";
            string todayStr = DateTime.Now.ToString("yyMMdd");
            string masterCode = $"{prefix}{todayStr}";

            var ms = await context.MasterSequence
                .FirstOrDefaultAsync(x =>
                    x.MasterSeqCode == masterCode &&
                    x.SequenceName == "RESERVATION");

            int nextSeq;

            if (ms == null)
            {
                nextSeq = 1;

                ms = new MasterSequence
                {
                    MasterSeqCode = masterCode,
                    SequenceName = "RESERVATION",
                    SeqNo = nextSeq
                };

                await repository.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSeq = ms.SeqNo;
            }

            await repository.SaveChangesAsync();

            return $"{prefix}{todayStr}{nextSeq:D4}";
        }

        // RESPONSE MAPPING
        private async Task<ResReservationObj> MapToResponse(long reservationId)
        {
            var reservation = await context.Reservation
                .Include(x => x.Rooms)
                .Include(x => x.Guests)
                .Include(x => x.RoomServices)
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId);

            int nights = (reservation.CheckOutDt - reservation.CheckInDt).Days;

            decimal roomTotal = nights * reservation.Rooms.PricePerNight;
            decimal serviceTotal = reservation.RoomServices.Sum(x => x.ServicePrice);

            return new ResReservationObj
            {
                ReservationId = reservation.ReservationId,
                ReservationIdNo = reservation.ReservationIdNo,

                GuestId = reservation.GuestId,
                GuestName = reservation.Guests?.FullName,

                RoomId = reservation.RoomId,
                RoomNumber = reservation.Rooms?.RoomNumber,

                CheckInDt = reservation.CheckInDt,
                CheckOutDt = reservation.CheckOutDt,

                TotalNights = nights,
                RoomPricePerNight = reservation.Rooms.PricePerNight,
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

        // PRICE CALCULATION
        private PricingResult CalculateTotal(
            DateTime checkIn,
            DateTime checkOut,
            decimal pricePerNight,
            List<ReqRoomServiceObj> services)
        {
            int nights = (checkOut - checkIn).Days;

            if (nights <= 0)
                throw new BusinessException(ExceptionConstant.INVALID_DATE);

            decimal roomTotal = nights * pricePerNight;

            decimal serviceTotal = 0;

            if (services != null && services.Any())
            {
                foreach (var s in services)
                {
                    if (s.ServiceDt < checkIn || s.ServiceDt > checkOut)
                        throw new BusinessException(ExceptionConstant.INVALID_SERVICE_DATE);

                    serviceTotal += s.ServicePrice;
                }
            }

            return new PricingResult
            {
                Nights = nights,
                RoomTotal = roomTotal,
                ServiceTotal = serviceTotal,
                GrandTotal = roomTotal + serviceTotal
            };
        }
    }
}