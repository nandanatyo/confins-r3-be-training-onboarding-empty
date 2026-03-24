using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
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
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        public ReservationTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService, IRoomTrObService iRoomTrObservice,
            IIntegrationService iIntegrationService,
            IReservationTrObService iReservationTrObService,
            IConfiguration iConfiguration
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iRoomTrObService = iRoomTrObservice;
            this.iReservationTrObService = iReservationTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        public async Task<ResReservationObj> AddReservation(ReqAddReservationObj req)
        {
            var tx = await context.Database.BeginTransactionAsync();

            try
            {
                var guestExists = await iGuestTrObService.Exists(
                    new ReqByIdObj { id = req.GuestId });

                if (!guestExists)
                    throw new Exception("Guest not found");

                var room = await iRoomTrObService.GetById(
                    new ReqByIdObj { id = req.RoomId });

                if (room == null)
                    throw new Exception("Room not found");

                var isRoomOverlapping = await iRoomTrObService.IsRoomBooked(
                    req.RoomId,
                    req.CheckInDt,
                    req.CheckOutDt);

                if (isRoomOverlapping)
                    throw new Exception("Room is already booked for selected dates");

                if (req.CheckOutDt <= req.CheckInDt)
                    throw new Exception("CheckOut must be greater than CheckIn");

                if (req.RoomServices != null)
                {
                    foreach (var svc in req.RoomServices)
                    {
                        if (svc.ServiceDt < req.CheckInDt ||
                            svc.ServiceDt > req.CheckOutDt)
                            throw new Exception("Service date must be between CheckIn and CheckOut");
                    }
                }

                var totalDay = (req.CheckOutDt - req.CheckInDt).Days;
                var roomTotal = totalDay * room.PricePerNight;

                decimal serviceTotal = 0;

                if (req.RoomServices != null)
                {
                    serviceTotal = req.RoomServices.Sum(x => x.ServicePrice);
                }

                var totalPrice = roomTotal + serviceTotal;

                var reservationNo = await iReservationTrObService.GenerateReservationNo();

                var reservation = new Reservation
                {
                    ReservationIdNo = reservationNo,
                    GuestId = req.GuestId,
                    RoomId = req.RoomId,
                    CheckInDT = req.CheckInDt,
                    CheckOutDT = req.CheckOutDt,
                    TotalPrice = totalPrice,

                    UsrCrt = "[No User]",
                    UsrUpd = "[No User]",
                    DtmCrt = DateTime.Now,
                    DtmUpd = DateTime.Now,
                    IntegrityValue = Guid.NewGuid().ToString()
                };

                await iReservationTrObService.InsertReservation(reservation);

                if (req.RoomServices != null && req.RoomServices.Any())
                {
                    var services = req.RoomServices.Select(x => new RoomService
                    {
                        ReservationId = reservation.ReservationId,
                        ServiceDescription = x.ServiceDescr,
                        ServicePrice = x.ServicePrice,
                        ServiceDT = x.ServiceDt,

                        UsrCrt = "[No User]",
                        UsrUpd = "[No User]",
                        DtmCrt = DateTime.Now,
                        DtmUpd = DateTime.Now,
                        IntegrityValue = Guid.NewGuid().ToString()
                    }).ToList();

                    await iReservationTrObService.InsertRoomServices(services);
                }

                room.RoomStat = "NA";
                await iRoomTrObService.Update(room);

                await tx.CommitAsync();

                return new ResReservationObj
                {
                    ReservationId = reservation.ReservationId,
                    ReservationIdNo = reservation.ReservationIdNo,
                    GuestId = reservation.GuestId,
                    RoomId = reservation.RoomId,
                    CheckInDate = reservation.CheckInDT,
                    CheckOutDate = reservation.CheckOutDT,
                    TotalPrice = reservation.TotalPrice
                };
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
        public async Task DeleteHouseKeepingTaskViaIntegration(ReqDeleteHouseKeepingTaskObj request)
        {
            //Code Here Integration

            ReqDeleteHouseKeepingTaskObj hoteldata = new ReqDeleteHouseKeepingTaskObj

            {
                ReservationIdNo = request.ReservationIdNo
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(

             iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], "ex.sendhoteldata.fanout", "queue_deletehousekeeping_jasonsw",
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(hoteldata, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),

                  IntegrationMapCode = "SEND_HOTEL_DATA_JASONSW",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });

        }
        public async Task<ResReservationObj> UpdateReservation(ReqUpdateReservationObj req)
        {
            var tx = await context.Database.BeginTransactionAsync();

            try
            {
                var reservation = await iReservationTrObService
                    .GetReservationById(new ReqByIdObj { id = req.ReservationId });

                if (reservation == null)
                    throw new Exception("Reservation not found");

                var guestExists = await iGuestTrObService.Exists(
                    new ReqByIdObj { id = req.GuestId });

                if (!guestExists)
                    throw new Exception("Guest not found");

                var room = await iRoomTrObService.GetById(
                    new ReqByIdObj { id = req.RoomId });

                if (room == null)
                    throw new Exception("Room not found");

                if (room.RoomStat != "AV" && room.RoomId != reservation.RoomId)
                    throw new Exception("Room is not available");

                if (req.CheckOutDt <= req.CheckInDt)
                    throw new Exception("CheckOut must be greater than CheckIn");

                if (req.RoomServices != null)
                {
                    foreach (var svc in req.RoomServices)
                    {
                        if (svc.ServiceDt < req.CheckInDt ||
                            svc.ServiceDt > req.CheckOutDt)
                            throw new Exception("Service date must be between CheckIn and CheckOut");
                    }
                }

                var totalDay = (req.CheckOutDt - req.CheckInDt).Days;
                var roomTotal = totalDay * room.PricePerNight;

                decimal serviceTotal = 0;

                if (req.RoomServices != null)
                {
                    serviceTotal = req.RoomServices.Sum(x => x.ServicePrice);
                }

                var totalPrice = roomTotal + serviceTotal;

                reservation.GuestId = req.GuestId;
                reservation.RoomId = req.RoomId;
                reservation.CheckInDT = req.CheckInDt;
                reservation.CheckOutDT = req.CheckOutDt;
                reservation.TotalPrice = totalPrice;
                reservation.UsrUpd = "[No User]";
                reservation.DtmUpd = DateTime.Now;
                reservation.IntegrityValue = Guid.NewGuid().ToString();

                await iReservationTrObService.UpdateReservation(reservation);

                await iReservationTrObService
                    .RemoveRoomServicesByReservationId(new ReqByIdObj { id = reservation.ReservationId });

                if (req.RoomServices != null && req.RoomServices.Any())
                {
                    var services = req.RoomServices.Select(x => new RoomService
                    {
                        ReservationId = reservation.ReservationId,
                        ServiceDescription = x.ServiceDescr,
                        ServicePrice = x.ServicePrice,
                        ServiceDT = x.ServiceDt,
                        UsrCrt = "[No User]",
                        UsrUpd = "[No User]",
                        DtmCrt = DateTime.Now,
                        DtmUpd = DateTime.Now,
                        IntegrityValue = Guid.NewGuid().ToString()
                    }).ToList();

                    await iReservationTrObService.InsertRoomServices(services);
                }

                await tx.CommitAsync();

                return new ResReservationObj
                {
                    ReservationId = reservation.ReservationId,
                    ReservationIdNo = reservation.ReservationIdNo,
                    GuestId = reservation.GuestId,
                    RoomId = reservation.RoomId,
                    CheckInDate = reservation.CheckInDT,
                    CheckOutDate = reservation.CheckOutDT,
                    TotalPrice = reservation.TotalPrice
                };
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
