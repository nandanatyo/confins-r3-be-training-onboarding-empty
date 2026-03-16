using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.General;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ReservationTrService : BaseService, IReservationTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IRoomServiceTrObService iRoomServiceTrObService;

        public ReservationTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IGuestTrObService iGuestTrObService,
            IRoomTrObService iRoomTrObService, IReservationTrObService iReservationTrObService,
            IRoomServiceTrObService iRoomServiceTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iRoomTrObService = iRoomTrObService;
            this.iReservationTrObService = iReservationTrObService;
            this.iRoomServiceTrObService = iRoomServiceTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> AddReservation(ReqAddReservationObj request)
        {
            if (request == null || request.RoomServices == null || !request.RoomServices.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty" });
            }
            ReqByIdObj ReqId = new()
            {
                Id = request.RoomId
            };
            Room targetRoom = await iRoomTrObService.GetRoomById(ReqId);
            if(targetRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room not found" });
            }
            if(targetRoom.RoomStat != "AV")
            {
                throw new AdInsCustomException(ExceptionConstant.LIMIT_REACHED, new[] { "Room is unavailable"});
            }
            ReqByNumberObj reqIdNo = new()
            {
                Number = request.GuestIdNo
            };
            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqIdNo);
            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest not found" });
            }
            decimal totalPrice = 0;
            Reservation reservation = new()
            {
                GuestId = guest.GuestId,
                RoomId = targetRoom.RoomId,
                CheckInDt = request.CheckInDt,
                CheckOutDt = request.CheckOutDt ?? null,
                ReservationIdNo = await generateReservationNo()
            };
            TimeSpan reservedDays = (TimeSpan)(request.CheckOutDt - request.CheckInDt);
            totalPrice += targetRoom.PricePerNight * reservedDays.Days;
            foreach(ReqAddRoomServiceObj service in request.RoomServices)
            {
                if (request.CheckOutDt.HasValue
                    && (service.ServiceDt < request.CheckInDt || service.ServiceDt > request.CheckOutDt))   
                {
                    throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Invalid date range" });
                }
                if(service.ServiceDt < request.CheckInDt)
                {
                    throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Invalid date range" });
                }
                RoomService newService = new RoomService()
                {
                    ServiceDescr = service.ServiceDescr,
                    ServicePrice = service.ServicePrice,
                    ServiceDt = service.ServiceDt,
                };
                reservation.Services.Add(newService);
                totalPrice += service.ServicePrice;
            }
            reservation.TotalPrice = totalPrice;
            try
            {
                await repository.AddAsync(reservation);
                await repository.SaveChangesAsync();
                return reservation;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditReservation(ReqEditReservationObj request)
        {
            if (request == null || request.RoomServices == null || !request.RoomServices.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty" });
            }
            ReqByIdObj reqId = new()
            {
                Id = request.ReservationId
            };
            Reservation reservation = await iReservationTrObService.GetReservationById(reqId);
            if(reservation == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Reservation not found" });
            }
            ReqByIdObj reqId2 = new()
            {
                Id = request.RoomId
            };
            Room targetRoom = await iRoomTrObService.GetRoomById(reqId2);
            if (targetRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Room not found" });
            }
            if (targetRoom.RoomStat != "AV")
            {
                throw new AdInsCustomException(ExceptionConstant.LIMIT_REACHED, new[] { "Room is unavailable" });
            }
            ReqByNumberObj reqNumber = new()
            {
                Number = request.GuestIdNo
            };
            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqNumber);
            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest not found" });
            }
            reservation.GuestId = guest.GuestId;
            reservation.RoomId = request.RoomId;
            reservation.CheckInDt = request.CheckInDt;
            reservation.CheckOutDt = request.CheckOutDt;
            decimal totalPrice = 0;
            TimeSpan reservedDays = (TimeSpan)(request.CheckOutDt - request.CheckInDt);
            totalPrice += targetRoom.PricePerNight * reservedDays.Days;
            List<object> oldServices = reservation.Services.Cast<object>().ToList();
            repository.RemoveRange(oldServices);
            reservation.Services.Clear();
            foreach(ReqAddRoomServiceObj service in request.RoomServices)
            {
                if (request.CheckOutDt.HasValue
                    && (service.ServiceDt < request.CheckInDt || service.ServiceDt > request.CheckOutDt))
                {
                    throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Invalid date range" });
                }
                if (service.ServiceDt < request.CheckInDt)
                {
                    throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Invalid date range" });
                }
                RoomService newService = new RoomService()
                {
                    ServiceDescr = service.ServiceDescr,
                    ServicePrice = service.ServicePrice,
                    ServiceDt = service.ServiceDt,
                };
                reservation.Services.Add(newService);
                totalPrice += service.ServicePrice;
            }
            reservation.TotalPrice = totalPrice;
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        private async Task<string> generateReservationNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string prefix = "RSV";
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == prefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new()
                {
                    SequenceName = prefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SeqNo;
            }
            ms.SeqNo++;
            string ReserveNo = $"{prefix}{todayDate}{nextSequenceNo:D4}";
            await repository.SaveChangesAsync();
            return ReserveNo;
        }
    }
}
