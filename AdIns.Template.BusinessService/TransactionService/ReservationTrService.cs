using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IReservationTrObService iReservationTrObService, IGuestTrObService iGuestTrObService, IRoomTrObService iRoomTrObService, IIntegrationService iIntegrationService, IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iReservationTrObService = iReservationTrObService;
            this.iGuestTrObService = iGuestTrObService;
            this.iRoomTrObService = iRoomTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }
        [Decorate(typeof(TransactionHandler))]

        public async Task<Reservation> AddReservation(ReqAddReservationObj request)
        {
            if (request == null || request.AddRoomServices == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REQUEST_NOT_FOUND);
            }


            Room currentRoom = await iRoomTrObService.GetRoomByNo(new ReqByCodeObj { code = request.RoomNumber });
            if (currentRoom == null)
                throw new AdInsCustomException(ExceptionConstant.ROOM_NOT_FOUND);

            if (currentRoom.RoomStat == "NA")
                throw new AdInsCustomException(ExceptionConstant.ROOM_NA);

            var isRoomBooked = await context.Reservation
                .AnyAsync(r =>
                    r.RoomId == currentRoom.RoomId &&
                    request.CheckInDt < r.CheckOutDt &&
                    request.CheckOutDt > r.CheckInDt
                );

            if (isRoomBooked)
                throw new AdInsCustomException(ExceptionConstant.ROOM_NA_DATE);

            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(new ReqByCodeObj { code = request.GuestIdNo });
            if (currentGuest == null)
                throw new AdInsCustomException(ExceptionConstant.GUEST_NOT_FOUND);

            int totalNights = (request.CheckOutDt.Date - request.CheckInDt.Date).Days;

            if (totalNights < 1)
                throw new AdInsCustomException(ExceptionConstant.MIN_CO_CI);

            if (request.CheckInDt > request.CheckOutDt)
                throw new AdInsCustomException(ExceptionConstant.CO_GT_CI);

            Reservation newReservation = new Reservation()
            {
                ReservationIdNo = GenerateReservationNo().Result,
                GuestId = currentGuest.GuestId,
                RoomId = currentRoom.RoomId,
                CheckInDt = request.CheckInDt,
                CheckOutDt = request.CheckOutDt
            };

            decimal totalServicePrice = 0;

            foreach (var roomService in request.AddRoomServices)
            {
                if (roomService.ServiceDt < request.CheckInDt || roomService.ServiceDt > request.CheckOutDt)
                {
                    throw new AdInsCustomException(ExceptionConstant.RS_BETWEEN_COCI);
                }

                RoomService newRoomService = new RoomService()
                {
                    ServiceDescr = roomService.ServiceDescr,
                    ServicePrice = roomService.ServicePrice,
                    ServiceDt = roomService.ServiceDt,
                };

                totalServicePrice += roomService.ServicePrice;

                newReservation.RoomServices.Add(newRoomService);
            }

            decimal totalPrice = totalServicePrice + (currentRoom.PricePerNight * totalNights);
            newReservation.TotalPrice = totalPrice;

            try
            {
                await repository.AddAsync(newReservation);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return newReservation;
        }

        public async Task<Reservation> UpdReservation(ReqUpdReservationObj request)
        {
            if (request == null || request.AddRoomServices == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REQUEST_NOT_FOUND);
            }

            Reservation currentReservation = await iReservationTrObService.GetReservationByIdNo(new ReqByCodeObj { code = request.ReservationIdNo });
            if (currentReservation == null)
                throw new AdInsCustomException(ExceptionConstant.RESERVATION_NOT_FOUND);

            Room currentRoom = await iRoomTrObService.GetRoomByNo(new ReqByCodeObj { code = request.RoomNumber });
            if (currentRoom == null)
                throw new AdInsCustomException(ExceptionConstant.ROOM_NOT_FOUND);

            if (currentRoom.RoomStat == "NA")
                throw new AdInsCustomException(ExceptionConstant.ROOM_NA);

            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(new ReqByCodeObj { code = request.GuestIdNo });
            if (currentGuest == null)
                throw new AdInsCustomException(ExceptionConstant.GUEST_NOT_FOUND);

            if (request.CheckInDt > request.CheckOutDt)
            {
                throw new AdInsCustomException(ExceptionConstant.CO_GT_CI);
            }
            currentReservation.GuestId = currentGuest.GuestId;
            currentReservation.RoomId = currentRoom.RoomId;
            currentReservation.CheckInDt = request.CheckInDt;
            currentReservation.CheckOutDt = request.CheckOutDt;

            context.RoomService.RemoveRange(currentReservation.RoomServices);
            currentReservation.RoomServices.Clear();

            decimal totalServicePrice = 0;

            foreach (var roomService in request.AddRoomServices)
            {
                if (roomService.ServiceDt < request.CheckInDt || roomService.ServiceDt > request.CheckOutDt)
                {
                    throw new AdInsCustomException(ExceptionConstant.RS_BETWEEN_COCI);
                }

                RoomService newRoomService = new RoomService()
                {
                    ServiceDescr = roomService.ServiceDescr,
                    ServicePrice = roomService.ServicePrice,
                    ServiceDt = roomService.ServiceDt
                };

                totalServicePrice += roomService.ServicePrice;

                currentReservation.RoomServices.Add(newRoomService);
            }

            int totalNights = (request.CheckOutDt.Date - request.CheckInDt.Date).Days;
            decimal totalPrice = totalServicePrice + (currentRoom.PricePerNight * totalNights);
            currentReservation.TotalPrice = totalPrice;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return currentReservation;
        }

        public async Task<string> GenerateReservationNo()
        {
            string TodayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "RSV";

            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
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
                nextSequenceNo = ms.SeqNo;
            }

            string orderNo = $"{orderPrefix}{TodayDate}{nextSequenceNo:D3}";
            ms.SeqNo = nextSequenceNo + 1;
            await repository.SaveChangesAsync();
            return orderNo;
        }

        public async Task DeleteHouseKeepingTaskViaIntegration(ReqDelHouseKeepingObj request)
        {
            //Code Here Integration

            ResDelHouseKeepingObj hoteldata = new ResDelHouseKeepingObj

            {
                RequestDateTime = request.RequestDateTime,
                ReservationIdNo = request.ReservationIdNo
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                CommonConstant.INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA,
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY],
              "ex.sendhoteldata.fanout",
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(hoteldata, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),

                  IntegrationMapCode = "HOUSEKEEPINGTASK_DEVA",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });

        }
    }
}
