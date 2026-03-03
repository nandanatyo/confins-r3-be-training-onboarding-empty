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

        public ReservationTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IGuestTrObService iGuestTrObService,
            IRoomTrObService iRoomTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqEditGuestObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST);
            }
            ReqByNumberObj reqIdNo = new()
            {
                Number = request.IdNo
            };
            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqIdNo);
            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }
            guest.FullName = string.IsNullOrWhiteSpace(request.FullName) ? guest.FullName : request.FullName;
            guest.Email = string.IsNullOrWhiteSpace(request.Email) ? guest.Email : request.Email;
            guest.Phone = string.IsNullOrWhiteSpace(request.Phone) ? guest.Phone : request.Phone;
            guest.Address = string.IsNullOrWhiteSpace(request.Address) ? guest.Address : request.Address;
            guest.ZipCode = string.IsNullOrWhiteSpace(request.Zipcode) ? guest.ZipCode : request.Zipcode;
            guest.Kecamatan = string.IsNullOrWhiteSpace(request.Kecamatan) ? guest.Kecamatan : request.Kecamatan;
            guest.Kelurahan = string.IsNullOrWhiteSpace(request.Kelurahan) ? guest.Kelurahan : request.Kelurahan;
            guest.City = string.IsNullOrWhiteSpace(request.City) ? guest.City : request.City;
            guest.IsVip = request.IsVip;
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> AddReservation(ReqAddReservationObj request)
        {
            if (request == null || request.RoomServices == null || !request.RoomServices.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST);
            }
            ReqByIdObj ReqId = new()
            {
                Id = request.RoomId
            };
            Room targetRoom = await iRoomTrObService.GetRoomById(ReqId);
            if(targetRoom == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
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
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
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
            totalPrice += targetRoom.PricePerNight;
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
        public Task EditReservation(ReqEditReservationObj request)
        {
            throw new NotImplementedException();
        }

        [Decorate(typeof(TransactionHandler))]
        public Task DeleteReservation(ReqByIdObj request)
        {
            throw new NotImplementedException();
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
            string ReserveNo = $"{prefix}{todayDate}{nextSequenceNo:D4}";
            await repository.SaveChangesAsync();
            return ReserveNo;
        }
    }
}
