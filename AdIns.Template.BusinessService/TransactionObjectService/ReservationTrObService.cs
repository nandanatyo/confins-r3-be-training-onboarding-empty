using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.RoomService;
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

        public async Task<Reservation> GetReservationById(ReqByIdObj request)
        {
            Reservation reservation = await context.Reservation.Where(x => x.ReservationId == request.Id).FirstOrDefaultAsync();
            return reservation ?? null;
        }

        public async Task<Reservation> GetReservationByGuestId(ReqByIdObj request)
        {
            Reservation reservation = await context.Reservation.Where(x => x.GuestId == request.Id).AsNoTracking().FirstOrDefaultAsync();
            return reservation ?? null;
        }

        public async Task<ResReservationDataObj> GetReservationDataById(ReqByIdObj request)
        {
            ResReservationDataObj res = await (from r in context.Reservation join g in context.Guest on r.GuestId equals g.GuestId
                                               join ro in context.Room on r.RoomId equals ro.RoomId join rs in context.RoomService
                                               on r.ReservationId equals rs.ReservationId into roomServicesGroup
                                               where r.ReservationId == request.Id
                                               select new ResReservationDataObj
                                               {
                                                   ReservationId = r.ReservationId,
                                                   ReservationNo = r.ReservationIdNo,
                                                   GuestIdNo = g.IdNo,
                                                   GuestName = g.FullName,
                                                   RoomId = ro.RoomId,
                                                   RoomNumber = ro.RoomNumber,
                                                   CheckInDate = r.CheckInDt,
                                                   CheckOutDate = (DateTime) r.CheckOutDt,
                                                   ListRoomService = roomServicesGroup
                                                    .Select(rs => new ResRoomServiceObj
                                                    {
                                                        ServiceDescr = rs.ServiceDescr,
                                                        ServiceDt = rs.ServiceDt,
                                                        ServicePrice = rs.ServicePrice
                                                    }).ToList()
                                               }).FirstOrDefaultAsync();
            return res;
        }
    }
}
