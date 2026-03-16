using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
            // Validate request
            if (req == null || req.ListAddRoomServiceObj == null)
            {
                throw new Exception("Invalid request");
            }

            // Check guest exists
            var guest = await context.Guest
                .FirstOrDefaultAsync(x => x.GuestId == req.GuestId);

            if (guest == null)
            {
                throw new Exception("Guest not found");
            }

            // Check room exists
            var room = await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == req.RoomId);

            if (room == null)
            {
                throw new Exception("Room not found");
            }

            // Ensure room is available
            if (room.RoomStat != "AV")
            {
                throw new Exception("Room not available");
            }

            // Calculate number of nights
            //if (req.CheckOutDt.HasValue)
            //{
            //    DateTime CheckOut = req.CheckOutDt.Value;
            //}
            int nights = (req.CheckOutDt.Value - req.CheckInDt).Days;
            if (nights <= 0)
            {
                throw new Exception("Invalid reservation dates");
            }

            // Calculate room total price
            decimal roomTotal = nights * room.PricePerNight;

            // Create new reservation
            Reservation newReservation = new Reservation()
            {
                ReservationIdNo = await GenerateReservationIdNo(),
                GuestId = req.GuestId,
                RoomId = req.RoomId,
                CheckInDateTime = req.CheckInDt,
                CheckOutDateTime = req.CheckOutDt,
                TotalPrice = 0 // temporary, will update later
            };

            // Insert reservation first so ReservationId is generated
            await repository.AddAsync(newReservation);
            await repository.SaveChangesAsync();

            decimal serviceTotal = 0;

            // Add room services
            foreach (ReqAddRoomService roomServiceObj in req.ListAddRoomServiceObj)
            {
                // Validate service date between checkin and checkout
                if (roomServiceObj.ServiceDt < req.CheckInDt || roomServiceObj.ServiceDt > req.CheckOutDt)
                {
                    throw new Exception("Service date must be between check-in and check-out");
                }

                RoomService newRoomService = new RoomService()
                {
                    ReservationId = newReservation.ReservationId,
                    ServiceDescr = roomServiceObj.ServiceDescr,
                    ServiceDt = roomServiceObj.ServiceDt,
                    ServicePrice = roomServiceObj.ServicePrice
                };

                serviceTotal += roomServiceObj.ServicePrice;

                await repository.AddAsync(newRoomService);
            }

            // Calculate final total price
            decimal totalAmount = roomTotal + serviceTotal;

            // Update reservation total price
            newReservation.TotalPrice = totalAmount;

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
