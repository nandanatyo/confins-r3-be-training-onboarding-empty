using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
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
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IGuestTrObService iGuestTrObService;

        public ReservationTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IReservationTrObService iReservationTrObService,
            IRoomTrObService iRoomTrObService,
            IGuestTrObService iGuestTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iReservationTrObService = iReservationTrObService;
            this.iRoomTrObService = iRoomTrObService;
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddReservation(ReqNewReservationObj req)
        {
            //  Validasi Room
            ReqByIdObj reqRoom = new ReqByIdObj() { Id = req.RoomId };
            Room room = iRoomTrObService.GetRoom(reqRoom).Result;
            if(room == null)
            {
                throw new Exception("AddReservation ERROR tidak exist RoomId: " + req.RoomId.ToString());
            }

            //  Validasi RoomStat harus AV
            if (!"AV".Equals(room.RoomStat))
            {
                throw new Exception("AddReservation ERROR kamar tidak avaible RoomId: " + req.RoomId.ToString());
            }

            //  Validasi Guest
            ReqByIdObj reqGuest = new ReqByIdObj() { Id = req.GuestId };
            Guest guest = iGuestTrObService.GetGuest(reqGuest).Result;
            if (guest == null)
            {
                throw new Exception("AddReservation ERROR tidak exist GuestId: " + req.GuestId.ToString());
            }

            //  Generate RESERVATION_ID_NO
            string sequenceCode = "RSV"; // harus dibuat global
            MasterSequence masterSequence = iReservationTrObService.GetMasterSequenceByCode(sequenceCode).Result;
            if(masterSequence == null)
            {
                masterSequence = new MasterSequence();
                masterSequence.MasterSeqCode = sequenceCode;
                masterSequence.SequenceName = "Reservation Sequence";
                masterSequence.SeqNo = 1;

                await repository.AddAsync(masterSequence);
            }

            //  Kalkulasi TOTAL_PRICE
            decimal totalPrice = 0;
            //foreach()
            totalPrice += room.PricePerNight;

            Reservation newReservation = new Reservation()
            {
                ReservationIdNo = sequenceCode + DateTime.Now.ToString("yyMMdd") + masterSequence.SeqNo.ToString(),
                GuestId = req.GuestId,
                RoomId = req.RoomId,
                CheckInDt = DateTime.Now,
                TotalPrice = totalPrice
            };

            //try
            //{
                await repository.AddAsync(newReservation);
                await repository.SaveChangesAsync();
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception(ex.InnerException.ToString());
            //}
        }
    }
}
