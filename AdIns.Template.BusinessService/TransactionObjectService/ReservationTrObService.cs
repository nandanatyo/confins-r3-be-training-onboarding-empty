using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }
        public async Task<Reservation> GetReservationById(ReqByIdObj req)
        {
            return await context.Reservations
                .Include(x => x.RoomServices)
                .FirstOrDefaultAsync(x => x.ReservationId == req.id);
        }

        public async Task InsertReservation(Reservation reservation)
        {
            await context.Reservations.AddAsync(reservation);
            await context.SaveChangesAsync();
        }

        public async Task UpdateReservation(Reservation reservation)
        {
            context.Reservations.Update(reservation);
            await context.SaveChangesAsync();
        }

        public async Task RemoveReservation(Reservation reservation)
        {
            context.Reservations.Remove(reservation);
            await context.SaveChangesAsync();
        }
        public async Task InsertRoomServices(List<RoomService> services)
        {
            await context.RoomServices.AddRangeAsync(services);
            await context.SaveChangesAsync();
        }

        public async Task RemoveRoomServicesByReservationId(ReqByIdObj req)
        {
            var services = await context.RoomServices
                .Where(x => x.ReservationId == req.id)
                .ToListAsync();

            context.RoomServices.RemoveRange(services);
            await context.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<string> GenerateReservationNo()
        {
            const string prefix = "RSV";
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            int todayInt = int.Parse(today);

            var ms = await context.MasterSequences
               .FirstOrDefaultAsync(x => x.SeqName == "RESERVATION" && x.MasterSeqId == todayInt);

            long nextSeq;

            if (ms == null)
            {
                nextSeq = 1;

                ms = new MasterSequence
                {
                    SeqName = "RESERVATION",
                    MasterSeqId = todayInt,
                    SeqNo = (int)nextSeq,
                    MasterSeqCode = "RSV",
                    UsrCrt = "[No User]",
                    UsrUpd = "[No User]",
                    DtmCrt = DateTime.Now,
                    DtmUpd = DateTime.Now,
                    IntegrityValue = Guid.NewGuid().ToString()
                };

                await context.MasterSequences.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSeq = ms.SeqNo;
            }

            await context.SaveChangesAsync();

            return $"{prefix}{today}{nextSeq:D4}";
        }

        public async Task<ResReservationObj> GetReservationByReservationCode(ReqByCodeObj reservationCode)
        {
            var reservation = await (
                from r in context.Reservations
                join g in context.Guests on r.GuestId equals g.GuestId
                where r.ReservationIdNo == reservationCode.code
                select new ResReservationObj
                {
                    ReservationId = r.ReservationId,
                    ReservationIdNo = r.ReservationIdNo,
                    GuestId = r.GuestId,
                    GuestName = g.FullName,
                    RoomId = r.RoomId,
                    CheckInDate = r.CheckInDT,
                    CheckOutDate = r.CheckOutDT,
                    TotalPrice = r.TotalPrice,
                    RoomServices = context.RoomServices
                        .Where(rs => rs.ReservationId == r.ReservationId)
                        .Select(rs => new ResRoomServiceObj
                        {
                            ServiceId = rs.ServiceId,
                            ServiceDescr = rs.ServiceDescription,
                            ServicePrice = rs.ServicePrice,
                            ServiceDt = rs.ServiceDT
                        }).ToList()
                }
            ).FirstOrDefaultAsync();

            return reservation;
        }
    }


}
