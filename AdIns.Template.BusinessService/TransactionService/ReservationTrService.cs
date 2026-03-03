using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;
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

        // ADD RESERVATION
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResReservationObj> AddReservation(ReqAddReservationObj req)
        {
            await ValidateReservation(req, null);

            string reservationNo = await GenerateReservationNo();

            var room = await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new Exception("Room tidak ditemukan");

            // 🔥 Hitung total pakai method baru
            var pricing = CalculateTotal(
                req.CheckInDt,
                req.CheckOutDt,
                room.PricePerNight,
                req.Services);

            // 🔥 Validasi total dari frontend
            if (Math.Abs(req.TotalPrice - pricing.GrandTotal) > 0.01m)
                throw new Exception("Total price mismatch");

            // 🔥 Buat entity reservation
            Reservation reservation = new Reservation
            {
                ReservationIdNo = reservationNo,
                GuestId = req.GuestId,
                RoomId = req.RoomId,
                CheckInDt = req.CheckInDt,
                CheckOutDt = req.CheckOutDt,
                TotalPrice = pricing.GrandTotal
            };

            // 🔥 Tambahkan room services (replace child pattern)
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

            await repository.AddAsync(reservation);
            await repository.SaveChangesAsync();

            return await MapToResponse(reservation.ReservationId);
        }

        // EDIT RESERVATION
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResReservationObj> EditReservation(ReqEditReservationObj req)
        {
            var existing = await context.Reservation
                .Include(x => x.RoomServices)
                .FirstOrDefaultAsync(x => x.ReservationId == req.ReservationId);

            if (existing == null)
                throw new Exception("Reservation tidak ditemukan");

            await ValidateReservationBasic(req);

            bool dateChanged =
                existing.CheckInDt != req.CheckInDt ||
                existing.CheckOutDt != req.CheckOutDt ||
                existing.RoomId != req.RoomId;

            if (dateChanged)
            {
                bool overlap = await iRoomTrObService
                    .HasOverlappingReservation(
                        req.RoomId,
                        req.CheckInDt,
                        req.CheckOutDt,
                        req.ReservationId);

                if (overlap)
                    throw new Exception("Room sudah dibooking di tanggal tersebut");
            }

            var room = await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
                throw new Exception("Room tidak ditemukan");

            var pricing = CalculateTotal(
                req.CheckInDt,
                req.CheckOutDt,
                room.PricePerNight,
                req.Services);

            if (Math.Abs(req.TotalPrice - pricing.GrandTotal) > 0.01m)
                throw new Exception("Total price mismatch");

            existing.GuestId = req.GuestId;
            existing.RoomId = req.RoomId;
            existing.CheckInDt = req.CheckInDt;
            existing.CheckOutDt = req.CheckOutDt;
            existing.TotalPrice = pricing.GrandTotal;

            context.RoomService.RemoveRange(existing.RoomServices);

            if (req.Services != null && req.Services.Any())
            {
                foreach (var s in req.Services)
                {
                    existing.RoomServices.Add(new RoomService
                    {
                        ServiceDescr = s.ServiceDescr,
                        ServicePrice = s.ServicePrice,
                        ServiceDt = s.ServiceDt
                    });
                }
            }

            await repository.SaveChangesAsync();

            return await MapToResponse(existing.ReservationId);
        }

        // VALIDATION
        private async Task ValidateReservation(
        ReqAddReservationObj req,
        long? editingId)
        {
            if (req.CheckOutDt <= req.CheckInDt)
                throw new Exception("Tanggal checkout tidak valid");

            var guest = await iGuestTrObService.GetById(req.GuestId);
            if (guest == null)
                throw new Exception("Guest tidak ditemukan");

            var room = await iRoomTrObService.GetById(req.RoomId);
            if (room == null)
                throw new Exception("Room tidak ditemukan");

            if (room.RoomStat != "AV")
                throw new Exception("Room sedang maintenance (NA)");

            bool overlap = await iRoomTrObService
                .HasOverlappingReservation(
                    req.RoomId,
                    req.CheckInDt,
                    req.CheckOutDt,
                    editingId);

            if (overlap)
                throw new Exception("Room sudah dibooking di tanggal tersebut");
        }

        // GENERATE RESERVATION NO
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

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteReservation(long reservationId)
        {
            var reservation = await context.Reservation
                .Include(x => x.RoomServices)
                .Include(x => x.Payment)
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId);

            if (reservation == null)
                throw new Exception("Reservation tidak ditemukan");

            if (reservation.Payment != null)
                throw new Exception("Reservation sudah memiliki payment, tidak bisa dihapus");

            if (reservation.CheckInDt <= DateTime.Now)
                throw new Exception("Reservation sudah berjalan atau sudah lewat tanggal check-in");

            if (reservation.RoomServices != null && reservation.RoomServices.Any())
                context.RoomService.RemoveRange(reservation.RoomServices);

            context.Reservation.Remove(reservation);

            await repository.SaveChangesAsync();
        }

        private async Task<ResReservationObj> MapToResponse(long reservationId)
        {
            var reservation = await context.Reservation
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .Include(x => x.RoomServices)
                .FirstOrDefaultAsync(x => x.ReservationId == reservationId);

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

        private async Task ValidateReservationBasic(ReqAddReservationObj req)
        {
            if (req.CheckOutDt <= req.CheckInDt)
                throw new Exception("Tanggal checkout tidak valid");

            var guest = await iGuestTrObService.GetById(req.GuestId);
            if (guest == null)
                throw new Exception("Guest tidak ditemukan");

            var room = await iRoomTrObService.GetById(req.RoomId);
            if (room == null)
                throw new Exception("Room tidak ditemukan");

            if (room.RoomStat != "AV")
                throw new Exception("Room sedang maintenance (NA)");
        }

        private PricingResult CalculateTotal(
            DateTime checkIn,
            DateTime checkOut,
            decimal pricePerNight,
            List<ReqRoomServiceObj> services)
        {
            int nights = (checkOut - checkIn).Days;

            if (nights <= 0)
                throw new Exception("Tanggal checkout tidak valid");

            decimal roomTotal = nights * pricePerNight;

            decimal serviceTotal = 0;

            if (services != null && services.Any())
            {
                foreach (var s in services)
                {
                    if (s.ServiceDt < checkIn || s.ServiceDt > checkOut)
                        throw new Exception("Service date harus diantara CheckIn dan CheckOut");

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
