using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private readonly IReservationTrObService iReservationTrObService;
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        public ReservationTrService(IReservationTrObService iReservationTrObService, IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            IHttpContextAccessor iHttpContextAssesor, TemplateContext context,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAssesor)
        {
            this.iReservationTrObService = iReservationTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<Reservation> AddEditReservation(ReqAddReservationAndRoomServiceObj request)
        {
            // 1. Common Validations
            if (request.CheckInDt > request.CheckOutDt)
            {
                throw new Exception("Check out date must be greater than check in date");
            }

            // 2. Resolve Room and Guest
            Room room = await context.Rooms.FirstOrDefaultAsync(x => x.RoomId == request.RoomId);
            if (room == null) throw new Exception("Room not found");
            if (room.RoomStat == "NA") throw new Exception("Room not available");

            Guest guest = await context.Guests.FirstOrDefaultAsync(x => x.IdNo == request.IdNo);
            if (guest == null) throw new Exception("Guest not found");

            // 3. Determine if this is ADD or EDIT
            Reservation reservation;
            bool isNew = string.IsNullOrEmpty(request.ReservationIdNo);

            if (isNew)
            {
                // Check for double booking (Only for new reservations)
                var isBooked = await context.Reservations.AnyAsync(r =>
                    r.RoomId == room.RoomId &&
                    request.CheckInDt < r.CheckOutDt &&
                    request.CheckOutDt > r.CheckInDt);

                if (isBooked) throw new Exception("Room is not available for the selected dates");

                reservation = new Reservation();
                reservation.ReservationIdNo = await GenerateOrderNo();
                await repository.AddAsync(reservation);
            }
            else
            {
                // Load existing reservation including its RoomServices
                reservation = await context.Reservations
                    .Include(r => r.RoomServices)
                    .FirstOrDefaultAsync(x => x.ReservationIdNo == request.ReservationIdNo);

                if (reservation == null) throw new Exception("Reservation not found");

                // Clear existing services to replace them
                context.RoomServices.RemoveRange(reservation.RoomServices);
                reservation.RoomServices.Clear();
            }

            // 4. Map General Fields
            reservation.GuestId = guest.GuestId;
            reservation.RoomId = room.RoomId;
            reservation.CheckInDt = request.CheckInDt;
            reservation.CheckOutDt = request.CheckOutDt;

            // 5. Handle Room Services & Calculate Price
            decimal totalServicePrice = 0;
            if (request.RoomServices != null)
            {
                foreach (var rsDto in request.RoomServices)
                {
                    if (rsDto.ServiceDt < request.CheckInDt || rsDto.ServiceDt > request.CheckOutDt)
                    {
                        throw new Exception("Service date must be between check in and check out date");
                    }

                    reservation.RoomServices.Add(new RoomService
                    {
                        ServiceDescr = rsDto.ServiceDesc,
                        ServicePrice = rsDto.ServicePrice,
                        ServiceDt = rsDto.ServiceDt
                    });

                    totalServicePrice += rsDto.ServicePrice;
                }
            }

            // 6. Final Calculation
            int nights = (request.CheckOutDt.Date - request.CheckInDt.Date).Days;
            reservation.TotalPrice = totalServicePrice + (nights * room.PricePerNight);

            // 7. Save to Database
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return reservation;
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> AddReservation(ReqAddReservationAndRoomServiceObj request)
        {
            Room room = await context.Rooms.Where(x => x.RoomNumber == request.RoomNumber).FirstOrDefaultAsync();
            //validasi room 
            if (room == null)
            {
                throw new Exception("Room not found");
            }
            if (room.RoomStat == "NA")
            {
                throw new Exception("Room not available");
            }
            if (request.CheckInDt > request.CheckOutDt)
            {
                throw new Exception("Check out date must be greater than check in date");
            }

            var bookedRoom = await context.Reservations
                .AnyAsync(r =>
                    r.RoomId == room.RoomId &&
                    request.CheckInDt < r.CheckOutDt &&
                    request.CheckOutDt > r.CheckInDt
                );

            if (bookedRoom)
            {
                throw new Exception("Room is not available for the selected dates");
            }


            //validasi guest
            Guest guest = await context.Guests.Where(x => x.IdNo == request.IdNo).FirstOrDefaultAsync();
            if (guest == null)
            {
                throw new Exception("Guest not found");
            }
            //masukkan RESERVATION ke database
            Reservation newReservation = new Reservation();
            newReservation.ReservationIdNo = await GenerateOrderNo();
            newReservation.GuestId = guest.GuestId;
            newReservation.RoomId = room.RoomId;
            newReservation.CheckInDt = request.CheckInDt;
            newReservation.CheckOutDt = request.CheckOutDt;
            newReservation.TotalPrice = 0;

            //masukkan ROOM SERVICE ke database
            decimal totalServicePrice = 0;
            if (request.RoomServices != null)
            {
                foreach(ReqAddRoomServiceObj roomService in request.RoomServices)
                {
                    if(roomService.ServiceDt < request.CheckInDt || roomService.ServiceDt > request.CheckOutDt)
                    {
                        throw new Exception("Service date must be between check in and check out date");
                    }

                    RoomService newRoomService = new RoomService();
                    newRoomService.ServiceDescr = roomService.ServiceDesc;
                    newRoomService.ServicePrice = roomService.ServicePrice;
                    newRoomService.ServiceDt = roomService.ServiceDt;

                    totalServicePrice += roomService.ServicePrice;

                    newReservation.RoomServices.Add(newRoomService);
                }
            }
            decimal totalPrice = 0;
            totalPrice = totalServicePrice + (request.CheckOutDt.Date - request.CheckInDt.Date).Days * room.PricePerNight;

            newReservation.TotalPrice = totalPrice;

            try
            {
                await repository.AddAsync(newReservation);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            return newReservation;

        }

        //EDIT RESERVATION
        public async Task<Reservation> EditReservation(ReqAddReservationAndRoomServiceObj req)
        {
            //check dulu apakah reservation id nya ada
            if(req == null || req.RoomServices == null)
            {
                throw new Exception("Request incomplete");
            }

            Reservation currentReservation = context.Reservations.Where(x => x.ReservationIdNo == req.ReservationIdNo).FirstOrDefaultAsync().Result;
            if(currentReservation == null)
            {
                throw new Exception("Reservation not found");
            }

            Room currentRoom = context.Rooms.Where(x => x.RoomNumber == req.RoomNumber).FirstOrDefaultAsync().Result;
            if (currentRoom == null)
            {
                throw new Exception("Room Number not found");
            }
            if (currentRoom.RoomStat == "NA")
            {
                throw new Exception("Room not available");
            }
            Guest currentGuest = context.Guests.Where(x => x.IdNo == req.IdNo).FirstOrDefaultAsync().Result;
            if(currentGuest == null)
            {
                throw new Exception("Guest not found");
            }
            if (req.CheckInDt > req.CheckOutDt)
            {
                throw new Exception("Check out date must be greater than check in date");
            }

            currentReservation.GuestId = currentGuest.GuestId;
            currentReservation.RoomId = currentRoom.RoomId;
            currentReservation.CheckInDt = req.CheckInDt;
            currentReservation.CheckOutDt = req.CheckOutDt;

            //edit room service
            context.RoomServices.RemoveRange(currentReservation.RoomServices);
            currentReservation.RoomServices.Clear();

            decimal totalServicePrice = 0;

            foreach (var roomService in req.RoomServices)
            {
                if (roomService.ServiceDt < req.CheckInDt || roomService.ServiceDt > req.CheckOutDt)
                {
                    throw new Exception("Room service date must be between check in and check out date");
                }

                RoomService newRoomService = new RoomService()
                {
                    ServiceDescr = roomService.ServiceDesc,
                    ServicePrice = roomService.ServicePrice,
                    ServiceDt = roomService.ServiceDt
                };

                totalServicePrice += roomService.ServicePrice;

                currentReservation.RoomServices.Add(newRoomService);
            }
            decimal totalPrice = 0;
            totalPrice = totalServicePrice + (req.CheckOutDt.Date - req.CheckInDt.Date).Days * currentRoom.PricePerNight;

            currentReservation.TotalPrice = totalPrice;
            
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            return currentReservation;


        }

        //GENERATE ORDER NO
        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "RSV";

            //baca dari table master sequence
            MasterSequence ms = await context.MasterSequences
                .Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                //insert
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                //update
                nextSequenceNo = ms.SeqNo + 1;
            }

            //001
            //0001
            string ReservationNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D4}";

            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();

            return ReservationNo;
        }


        public async Task DeleteHouseKeepingTaskViaIntegration_Darlene(ReqDeleteHouseKeepingTaskObj request)
        {
            ReqDeleteHouseKeepingTaskObj hotelData = new ReqDeleteHouseKeepingTaskObj
            {
                ReservationIdNo = request.ReservationIdNo
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], "ex.sendhoteldata", "queue_deletehousekeeping_darlene",
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(hotelData, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = "HOUSEKEEPINGTASK_DARLENE",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }


    }
}
