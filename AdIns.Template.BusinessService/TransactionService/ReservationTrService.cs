using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.RoomService;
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
        private TemplateContext context;
        private readonly IRepository repository;
        IRoomTrObService iRoomTrObService;
        IGuestTrObService iGuestTrObService;
        public ReservationTrService(
            TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IRoomTrObService iRoomTrObService,
            IGuestTrObService iGuestTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iRoomTrObService = iRoomTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> EditReservationAndRS(ReqAddReservationAndRSObj req)
        {
            var existingReservation = await context.Reservation.Where(x => x.ReservationIdNo == req.ReservationIdNo).FirstOrDefaultAsync();

            try
            {
                existingReservation.GuestId = req.GuestId;
                existingReservation.ReservationIdNo = req.ReservationIdNo;
                existingReservation.CheckInDateTime = req.CheckInDt;
                existingReservation.CheckOutDateTime = req.CheckOutDt;

                var oldRoomServices = await context.RoomService.Where(x => x.ReservationId == existingReservation.ReservationId).ToListAsync();
                context.RoomService.RemoveRange(oldRoomServices);
                List<ReqAddRoomService> listReq = req.ListAddRoomServiceObj;

                foreach (ReqAddRoomService roomService in listReq)
                {
                    RoomService newRoomService = new RoomService()
                    {
                        ServiceDescr = roomService.ServiceDescr,
                        ServiceDt = roomService.ServiceDt,
                        ReservationId = roomService.ReservationId,
                        ServicePrice = roomService.ServicePrice

                    };
                    context.RoomService.Add(newRoomService);
                }
                await repository.SaveChangesAsync();
                return existingReservation;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed");
            }


        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Reservation> AddReservationAndRS(ReqAddReservationAndRSObj req)
        {
            if (req == null || req.ListAddRoomServiceObj == null || !req.ListAddRoomServiceObj.Any())
            {
                //throw
            }

            if (string.IsNullOrWhiteSpace(req.ReservationIdNo))
            {
                //throw
            }
            ReqByNameObj reqByNameObj = new ReqByNameObj()
            {
                name = req.ReservationIdNo
            };
            Guest guest = iGuestTrObService.GetGuestByName(reqByNameObj).Result;
            if (guest == null)
            {
                //throw
            }

            Reservation newReservation = new Reservation()
            {
                ReservationIdNo = GenerateReservationIdNo().Result,
                CheckInDateTime = req.CheckInDt == DateTime.MinValue ? DateTime.Now : req.CheckInDt,
                TotalPrice = 0,
                GuestId = req.GuestId,

            };

            decimal totalAmount = 0;
            foreach (ReqAddRoomService roomServiceObj in req.ListAddRoomServiceObj)
            {
                //check product

                RoomService newRoomService = new RoomService()
                {
                    ServiceDescr = "Desc",
                    ServicePrice = 0,
                    ServiceDt = DateTime.Now
                };
                await repository.AddAsync(newRoomService);
            }

            await repository.SaveChangesAsync();
            return newReservation;
        }

        public async Task<string> GenerateReservationIdNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMddd");
            string orderPrefix = "RSV";

            //baca dari table Master Sequence
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (ms == null)
            {
                //insert
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix,
                };
                await context.AddAsync(ms);
            }
            else
            {
                //update
                nextSequenceNo = ms.SeqNo;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D4}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }

    }
}
