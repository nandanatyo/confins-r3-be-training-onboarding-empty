using AdIns.Core.Service;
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

        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Reservation> GetReservationByIdNo(ReqByCodeObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.ReservationIdNo == req.code).FirstOrDefaultAsync().Result;
            return reservation;
        }

        public async Task<Reservation> GetReservationByRoomId(ReqByIdObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.RoomId == req.id).FirstOrDefaultAsync().Result;
            return reservation;
        }

        public async Task<ResReservationObj> GetReservationByReservNo(ReqByCodeObj req)
        {
            ResReservationObj res = await (from r in context.Reservation
                                           join g in context.Guest
                                           on r.GuestId equals g.GuestId
                                           join ro in context.Room
                                           on r.RoomId equals ro.RoomId
                                           where r.ReservationIdNo == req.code
                                           select new ResReservationObj
                                           {
                                               ReservationIdNo = r.ReservationIdNo,
                                               GuestIdNo = g.IdNo,
                                               FullName = g.FullName,
                                               RoomNumber = ro.RoomNumber,
                                               CheckInDt = r.CheckInDt,
                                               CheckOutDt = r.CheckOutDt,
                                           }).AsNoTracking().FirstOrDefaultAsync();

            return res;
        }
    }
}
