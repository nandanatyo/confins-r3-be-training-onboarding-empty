using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Guest;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class ReservationTrService: BaseService, IReservationTrService
	{
        private TemplateContext context;
        private IRepository repository;
        private readonly IReservationTrObjService iReservationTrObjService;
        private readonly IRoomTrObjService iRoomTrObjService;
        private readonly IGuestTrObjService iGuestTrObjService;

        public ReservationTrService(TemplateContext _context, Func<BaseDbContext, IRepository> _repository, IHttpContextAccessor _iHttpContextAccessor, IReservationTrObjService _iReservationTrObjService, IRoomTrObjService _iRoomTrObjService, IGuestTrObjService _iGuestTrObjService) : base(_iHttpContextAccessor)
		{
            this.context = _context;
            this.repository = _repository(context);
            this.iReservationTrObjService = _iReservationTrObjService;
            this.iRoomTrObjService = _iRoomTrObjService;
            this.iGuestTrObjService = _iGuestTrObjService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddReservation(ReqAddReservationAndListRoomServiceObj request)
        {

            ReqByIdObj req = new ReqByIdObj()
            {
                Id = request.GuestId
            };
            Guest guest = iGuestTrObjService.GetGuestByGuestId(req).Result;
            if (guest == null) throw new Exception("Guest does not exist");

            // Validasi AV
            ReqRoomByRoomIdObj req2 = new ReqRoomByRoomIdObj()
            {
                RoomId = request.RoomId
            };
            Room room = iRoomTrObjService.GetRoomByRoomId(req2).Result;
            if (room == null || !room.RoomStat.Equals(CommonConstant.ROOM_AVAILABLE)) throw new Exception("Room is not available");

            // Validasi room service dan hitung price
            var checkInDt = request.CheckInDt;
            var checkOutDt = request.CheckOutDt;
            decimal totalPrice = room.PricePerNight;

            List<ReqRoomServiceObj> listRoomService = request.ListRoomServiceObj.RoomServiceObj;
            foreach (ReqRoomServiceObj service in listRoomService)
            {
               if (service.ServiceDt <= checkInDt || service.ServiceDt >= checkOutDt)
               {
                    throw new Exception("Room service is out of date range");
               }
                totalPrice += service.ServicePrice;
            }

            // New entity
            Reservation newReservation = new Reservation()
            {
                ReservationIdNo = await GenerateReservationIdNo(),
                GuestId = request.GuestId,
                RoomId = request.RoomId,
                CheckInDt = request.CheckInDt,
                CheckOutDt = request.CheckOutDt,
                TotalPrice = totalPrice
            };

            try
            {
                await repository.AddAsync(newReservation);
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task UpdateReservation(ReqUpdateReservationObj request)
        {
            ReqReservationByReservationIdObj reservationId = new ReqReservationByReservationIdObj()
            {
                ReservationId = request.ReservationId
            };
            Reservation existingReservation = iReservationTrObjService.GetReservationByReservationId(reservationId).Result;
            if (existingReservation == null)
            {
                throw new Exception("Reservation does not exist");
            }

            if (request.ReservationIdNo != null) existingReservation.ReservationIdNo = request.ReservationIdNo;
            if (request.GuestId != null) existingReservation.GuestId = request.GuestId;
            if (request.RoomId != null) existingReservation.RoomId = request.RoomId;
            if (request.CheckInDt != null) existingReservation.CheckInDt = request.CheckInDt;
            if (request.CheckOutDt != null) existingReservation.CheckOutDt = request.CheckOutDt;
            if (request.TotalPrice != null) existingReservation.TotalPrice = request.TotalPrice;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }

        public async Task<string> GenerateReservationIdNo()
        {
            string todayDate = DateTime.Now.ToString(CommonConstant.DATE_FORMAT_1);
            string orderPrefix = CommonConstant.ORDER_PREFIX;

            MasterSequence masterSequence = await context.MasterSequence.Where(a => a.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (masterSequence == null)
            {
                nextSequenceNo = 1;
                masterSequence = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await repository.AddAsync(masterSequence);
            }
            else
            {
                nextSequenceNo = (int) masterSequence.SeqNo;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}";
            masterSequence.SeqNo = masterSequence.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}

