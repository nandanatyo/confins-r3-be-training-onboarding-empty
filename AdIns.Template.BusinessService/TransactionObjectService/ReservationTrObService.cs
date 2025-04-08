using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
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
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<Reservation>> GetReservationListByGuestId(ReqByIdObj request)
        {
            List<Reservation> reservationList = await context.Reservation.Where(Q => Q.GuestId == request.Id).ToListAsync();

            if (reservationList.Count == 0)
            {
                return new List<Reservation>();
            }

            return reservationList;
        }

        public async Task<RoomService> GetRoomServiceByReservationId(ReqByIdObj req)
        {
            RoomService roomservice = context.RoomService.Where(x => x.ReservationId == req.Id).AsNoTracking().FirstOrDefaultAsync().Result;

            return roomservice;
        }

        public async Task<Reservation> GetRoomServiceByReservationNo(ReqByCodeObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.ReservationNo == req.Code).FirstOrDefaultAsync().Result;

            return reservation;
        }

        public async Task<string> GenerateReservationNo()
        {
            try
            {
                string todayDate = DateTime.Now.ToString("yyMMdd");
                string reservationPrefix = "RSV";

                var ms = await context.MasterSequence
                                      .Where(s => s.MasterSeqCode == "RSV")
                                      .FirstOrDefaultAsync();

                int nextSequenceNo;

                if (ms == null)
                {
                    nextSequenceNo = 1;
                    ms = new MasterSequence
                    {
                        SequenceName = reservationPrefix,
                        SequenceNo = nextSequenceNo,
                        MasterSeqCode = "RSV",
                    };
                    await context.MasterSequence.AddAsync(ms);
                }
                else
                {
                    nextSequenceNo = ms.SequenceNo;
                }

                string ReservationNo = $"{reservationPrefix}{todayDate}{nextSequenceNo:D4}";

                ms.SequenceNo = ms.SequenceNo + 1;

                await context.SaveChangesAsync();

                //Format: RSVyymmdd(0001)
                return ReservationNo;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GenerateReservationNo: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        public async Task<ResListReservationDetailObj> GetReservationDetailByReservationNo(ReqByCodeObj req)
        {
            ResListReservationDetailObj res = new ResListReservationDetailObj();

            res.ListReservationDetailByReservationNo = (from rs in context.RoomService
                                            join r in context.Reservation on rs.ReservationId equals r.ReservationId
                                            join g in context.Guest on r.GuestId equals g.GuestId
                                            join ro in context.Room on r.RoomId equals ro.RoomId
                                                  where r.ReservationNo == req.Code
                                            select new ResReservationDetailObj
                                            {
                                                ReservationNo = r.ReservationNo,
                                                CheckInDt = r.CheckInDt,
                                                CheckOutDt = r.CheckOutDt,
                                                TotalPrice = r.TotalPrice,
                                                GuestId = g.GuestId,
                                                RoomNumber = ro.RoomNumber,
                                                PricePerNight = ro.PricePerNight,
                                                ServiceDescr = rs.ServiceDescr,
                                                ServicePrice = rs.ServicePrice,
                                                ServiceDt = rs.ServiceDt,
                                            }).ToList();

            return res;
        }

    }
}
