using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Service.QueryService;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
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
        private readonly IReservationTrObService iReservationTrObService;

        public ReservationTrService(TemplateContext context, IReservationTrObService iReservationTrObService, IRoomTrObService iRoomTrObService, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRoomTrObService = iRoomTrObService;
            this.iReservationTrObService = iReservationTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddNewReservation(ReqReservationObj request)
        {
            List<Room> roomList = new List<Room>();
            decimal sumPrice = 0;

            Room room = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
            {
                Id = request.RoomId
            });

            if (room == null)
            {
                string[] err = { "Room" + request.RoomId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (room.RoomStat != CommonConstant.ROOM_AVAILABLE)
            {
                throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
            }

            roomList.Add(room);

            if (room.ConnectedRoomId != null)
            {
                Room connectedRoom = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
                {
                    Id = request.RoomId
                });
                roomList.Add(connectedRoom);
            }

            if (request.CheckInDt.Date > request.CheckOutDt.Date || request.CheckInDt.Date < DateTime.UtcNow.Date)
            {
                string[] err = { "Check In" };
                throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
            }

            TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;

            roomList.Sum(x => x.PricePerNight * reservedDays.Days);

            Reservation newReservation = new Reservation
            {
                ReservationNo = await iReservationTrObService.GenerateReservationNo(),
                GuestId = request.GuestId,
                RoomId = request.RoomId,
                CheckInDt = request.CheckInDt,
                CheckOutDt = request.CheckOutDt,
            };

            foreach (RoomServiceObj service in request.ListRoomServices)
            {
                if (service.ServiceDt.Date > request.CheckOutDt.Date || service.ServiceDt.Date < request.CheckInDt.Date)
                {
                    string[] err = { "Service Date Time " };
                    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
                }
                sumPrice += service.ServicePrice;

                RoomService newService = new RoomService
                {
                    ServiceDescr = service.ServiceDescr,
                    ServiceDt = service.ServiceDt,
                    ServicePrice = service.ServicePrice,
                };
                newReservation.Reservation_RoomService.Add(newService);
            }

            newReservation.TotalPrice = sumPrice;

            await repository.AddAsync(newReservation);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditReservation(ReqReservationObj request)
        {
            try
            {
                if (request == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Request tidak boleh kosong." });

                if (string.IsNullOrWhiteSpace(request.ReservationNo))
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ReservationNo tidak boleh kosong." });

                var existingReservation = await context.Reservation
                                                       .Where(r => r.ReservationNo == request.ReservationNo)
                                                       .FirstOrDefaultAsync();

                if (existingReservation == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Reservasi dengan No {request.ReservationNo} tidak ditemukan." });

                List<Room> roomList = new List<Room>();
                decimal sumPrice = 0;

                Room room = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
                {
                    Id = request.RoomId
                });

                if (room == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Kamar dengan ID {request.RoomId} tidak ditemukan." });

                if (room.RoomStat != CommonConstant.ROOM_AVAILABLE && room.RoomId != existingReservation.RoomId)
                    throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);

                roomList.Add(room);

                if (room.ConnectedRoomId != null)
                {
                    Room connectedRoom = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
                    {
                        Id = room.ConnectedRoomId.Value
                    });
                    roomList.Add(connectedRoom);
                }

                if (request.CheckInDt.Date > request.CheckOutDt.Date || request.CheckInDt.Date < DateTime.UtcNow.Date)
                    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[] { "Tanggal Check In tidak valid." });

                TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
                sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);

                existingReservation.GuestId = request.GuestId;
                existingReservation.RoomId = request.RoomId;
                existingReservation.CheckInDt = request.CheckInDt;
                existingReservation.CheckOutDt = request.CheckOutDt;

                var existingServices = await context.RoomService
                                                    .Where(rs => rs.ReservationId == existingReservation.ReservationId)
                                                    .ToListAsync();

                context.RoomService.RemoveRange(existingServices);
                await repository.SaveChangesAsync();

                foreach (RoomServiceObj service in request.ListRoomServices)
                {
                    if (service.ServiceDt.Date > request.CheckOutDt.Date || service.ServiceDt.Date < request.CheckInDt.Date)
                        throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[] { "Tanggal Layanan tidak valid." });

                    sumPrice += service.ServicePrice;

                    RoomService newService = new RoomService
                    {
                        ServiceDescr = service.ServiceDescr,
                        ServiceDt = service.ServiceDt,
                        ServicePrice = service.ServicePrice,
                        ReservationId = existingReservation.ReservationId
                    };

                    await repository.AddAsync(newService);
                }

                existingReservation.TotalPrice = sumPrice;
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in EditReservation: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public async Task CancelReservation(ReqByReservationIdObj request)
        {

            Reservation reservation = await context.Reservation
                .FirstOrDefaultAsync(Q => Q.ReservationId == request.ReservationId);

            if (reservation == null)
            {
                throw new AdInsCustomException(ExceptionConstant.NO_RES);
            }

            long guestId = reservation.GuestId;

            List<Reservation> reservationList = await iReservationTrObService.GetReservationListByGuestId(new ReqByIdObj
            {
                Id = guestId
            });

            if (reservationList.Count == 0)
            {
                throw new AdInsCustomException(ExceptionConstant.NO_RES);
            }

            List<long> reservationIdList = reservationList.Select(Q => Q.ReservationId).ToList();

            List<long> paymentList = await context.Payment
                .Where(Q => reservationIdList.Contains(Q.ReservationId))
                .Select(Q => Q.ReservationId)
                .ToListAsync();

            List<Reservation> deletedReservationList = reservationList
                .Where(Q => !paymentList.Contains(Q.ReservationId))
                .ToList();

            List<long> deletedReservationIdList = deletedReservationList.Select(Q => Q.ReservationId).ToList();


            if (deletedReservationIdList.Count == 0)
            {
                throw new AdInsCustomException(ExceptionConstant.NO_RES);
            }

            List<RoomService> deletedServiceList = await context.RoomService
                .Where(Q => deletedReservationIdList.Contains(Q.ReservationId))
                .ToListAsync();

            repository.RemoveRange(deletedServiceList.ToList<object>());
            repository.RemoveRange(deletedReservationList.ToList<object>());
            await repository.SaveChangesAsync();
        }



    }
}
