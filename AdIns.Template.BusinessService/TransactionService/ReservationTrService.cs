using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.Common.Exceptions;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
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
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationTrService(
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor,
            IRoomTrObService iRoomTrObService,
            IGuestTrObService iGuestTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
            this.iGuestTrObService = iGuestTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        private class PricingResult
        {
            public int Nights { get; set; }
            public decimal RoomTotal { get; set; }
            public decimal ServiceTotal { get; set; }
            public decimal GrandTotal { get; set; }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteHouseKeepingTask(ReqDeleteHouseKeepingObj req)
        {
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], "ex.HOUSEKEEPINGTASK_TYO", iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], 
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(req, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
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
                throw new BusinessException(ExceptionConstant.ROOM_NOT_FOUND);

            // Hitung total pakai method baru
            var pricing = CalculateTotal(
                req.CheckInDt,
                req.CheckOutDt,
                room.PricePerNight,
                req.Services);

            // Validasi total dari frontend
            //if (Math.Abs(req.TotalPrice - pricing.GrandTotal) > 0.01m)
            //    throw new BusinessException(ExceptionConstant.TOTAL_PRICE_MISMATCH);

            // Buat entity reservation
            Reservation reservation = new Reservation
            {
                ReservationIdNo = reservationNo,
                GuestId = req.GuestId,
                RoomId = req.RoomId,
                CheckInDt = req.CheckInDt,
                CheckOutDt = req.CheckOutDt,
                TotalPrice = pricing.GrandTotal
            };

            // Tambahkan room services (replace child pattern)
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
                throw new BusinessException(ExceptionConstant.RESERVATION_NOT_FOUND);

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
                    throw new BusinessException(ExceptionConstant.ROOM_ALREADY_BOOKED);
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

            //if (Math.Abs(req.TotalPrice - pricing.GrandTotal) > 0.01m)
            //    throw new Exception("Total price mismatch");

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
                throw new BusinessException(ExceptionConstant.INVALID_DATE);

            var guest = await iGuestTrObService.GetById(req.GuestId);
            if (guest == null)
                throw new BusinessException(ExceptionConstant.GUEST_NOT_FOUND);

            var room = await iRoomTrObService.GetById(req.RoomId);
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
                throw new BusinessException(ExceptionConstant.RESERVATION_HAS_PAYMENT);

            if (reservation.CheckInDt <= DateTime.Now)
                throw new BusinessException(ExceptionConstant.RESERVATION_ALREADY_STARTED);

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
                throw new BusinessException(ExceptionConstant.INVALID_DATE);

            var guest = await iGuestTrObService.GetById(req.GuestId);
            if (guest == null)
                throw new BusinessException(ExceptionConstant.GUEST_NOT_FOUND);

            var room = await iRoomTrObService.GetById(req.RoomId);
            if (room == null)
                throw new BusinessException(ExceptionConstant.ROOM_NOT_FOUND);

            if (room.RoomStat != "AV")
                throw new BusinessException(ExceptionConstant.ROOM_NOT_AVAILABLE);
        }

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
