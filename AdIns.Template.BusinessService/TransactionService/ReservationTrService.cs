using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Service;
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
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IReservationTrObService reservationTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IReservationTrObService reservationTrObService, IIntegrationService iIntegrationService, IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.reservationTrObService = reservationTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> AddReservation(ReqAddEditReservationObj request)
        {
            try
            {
                reservationTrObService.ValidateReservationRequest(request);

                Room room = await context.Rooms
                    .FirstOrDefaultAsync(r => r.RoomId == request.RoomId);

                if (room == null)
                {
                    throw new Exception("Room not found");
                }

                if (room.RoomStat != CommonConstant.ROOM_STATUS_AVAILABLE)
                {
                    throw new Exception("Room status must be available");
                }

                bool guestExists = await context.Guests
                    .AnyAsync(g => g.GuestId == request.GuestId);

                if (!guestExists)
                {
                    throw new Exception("Guest not found");
                }

                reservationTrObService.ValidateServiceDates(request.RoomServices, request.CheckInDt, request.CheckOutDt);

                string reservationIdNo = await reservationTrObService.GenerateReservationNo();

                decimal roomPrice = reservationTrObService.CalculateRoomPrice(room, request.CheckInDt, request.CheckOutDt);
                decimal servicesPrice = reservationTrObService.CalculateServicesPrice(request.RoomServices);
                decimal totalPrice = roomPrice + servicesPrice;

                Reservation reservation = new Reservation()
                {
                    ReservationIdNo = reservationIdNo,
                    GuestId = request.GuestId,
                    RoomId = request.RoomId,
                    CheckInDt = request.CheckInDt,
                    CheckOutDt = request.CheckOutDt,
                    TotalPrice = totalPrice
                };

                await repository.AddAsync(reservation);
                await repository.SaveChangesAsync();

                if (request.RoomServices != null && request.RoomServices.Count > 0)
                {
                    foreach (var service in request.RoomServices)
                    {
                        RoomService roomService = new RoomService()
                        {
                            ReservationId = reservation.ReservationId,
                            ServiceDescr = service.ServiceDescr,
                            ServicePrice = service.ServicePrice,
                            ServiceDt = service.ServiceDt
                        };

                        await repository.AddAsync(roomService);
                    }

                    await repository.SaveChangesAsync();
                }
                return reservation;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding reservation: {ex.Message}", ex);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> EditReservation(ReqAddEditReservationObj request)
        {
            try
            {
                if (!request.ReservationId.HasValue)
                {
                    throw new Exception("Reservation ID is required for edit");
                }

                reservationTrObService.ValidateReservationRequest(request);

                Reservation reservation = await context.Reservations
                    .Include(r => r.Reservation_RoomServices)
                    .FirstOrDefaultAsync(r => r.ReservationId == request.ReservationId.Value);

                if (reservation == null)
                {
                    throw new Exception("Reservation not found");
                }

                Room room = await context.Rooms
                    .FirstOrDefaultAsync(r => r.RoomId == request.RoomId);

                if (room == null)
                {
                    throw new Exception("Room not found");
                }

                if (room.RoomStat != CommonConstant.ROOM_STATUS_AVAILABLE)
                {
                    throw new Exception("Room status must be available");
                }

                bool guestExists = await context.Guests
                    .AnyAsync(g => g.GuestId == request.GuestId);

                if (!guestExists)
                {
                    throw new Exception("Guest not found");
                }

                reservationTrObService.ValidateServiceDates(request.RoomServices, request.CheckInDt, request.CheckOutDt);

                var existingServices = reservation.Reservation_RoomServices.ToList();
                foreach (var service in existingServices)
                {
                    repository.Remove(service);
                }

                reservation.GuestId = request.GuestId;
                reservation.RoomId = request.RoomId;
                reservation.CheckInDt = request.CheckInDt;
                reservation.CheckOutDt = request.CheckOutDt;

                decimal roomPrice = reservationTrObService.CalculateRoomPrice(room, request.CheckInDt, request.CheckOutDt);
                decimal servicesPrice = reservationTrObService.CalculateServicesPrice(request.RoomServices);
                reservation.TotalPrice = roomPrice + servicesPrice;

                await repository.SaveChangesAsync();

                if (request.RoomServices != null && request.RoomServices.Count > 0)
                {
                    foreach (var service in request.RoomServices)
                    {
                        RoomService roomService = new RoomService()
                        {
                            ReservationId = reservation.ReservationId,
                            ServiceDescr = service.ServiceDescr,
                            ServicePrice = service.ServicePrice,
                            ServiceDt = service.ServiceDt
                        };

                        await repository.AddAsync(roomService);
                    }

                    await repository.SaveChangesAsync();
                }

                return reservation;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error editing reservation: {ex.Message}", ex);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteReservation(ReqByIdObj req)
        {
            try
            {
                Reservation reservation = await context.Reservations
                    .Include(r => r.Reservation_RoomServices)
                    .FirstOrDefaultAsync(r => r.ReservationId == req.Id);

                if (reservation == null)
                {
                    throw new Exception("Reservation not found");
                }

                var roomServices = reservation.Reservation_RoomServices.ToList();
                foreach (var service in roomServices)
                {
                    repository.Remove(service);
                }

                Payment payment = await context.Payments
                    .FirstOrDefaultAsync(p => p.ReservationId == req.Id);

                if (payment != null)
                {
                    repository.Remove(payment);
                }

                repository.Remove(reservation);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting reservation: {ex.Message}", ex);
            }
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteHouseKeepingTask(ReqByNoObj req)
        {
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], "ex.sendhoteldata.fanout", CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY,
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(req, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_CUST_DATA,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString(),
              });
        }
    }
}
