using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ReservationTrObService : BaseService, IReservationTrObService
    {
        private readonly TemplateContext context;
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResListRoomServiceObj> GetReservationDetailsByResNo(ReqByNameObj req)
        {
            ResListRoomServiceObj res = new ResListRoomServiceObj();
            var query = await (from r in context.Reservation
                               join g in context.Guest
                               on r.GuestId equals g.GuestId
                               join rm in context.Room
                               on r.RoomId equals rm.RoomId
                               where r.ReservationIdNo == req.name
                               select new
                               {
                                   Reservation = r,
                                   GuestName = g.FullName,
                                   RoomNumber = rm.RoomNumber,
                                   IsVip = g.IsVip,
                                   RoomPrice = rm.PricePerNight,
                               }).AsNoTracking().FirstOrDefaultAsync();

            res.RoomId = query.Reservation.RoomId;
            res.RoomNumber = query.RoomNumber;
            res.GuestName = query.GuestName;
            res.GuestId = query.Reservation.GuestId;
            res.IsVip = query.IsVip;
            res.CheckInDt = query.Reservation.CheckInDateTime;
            res.CheckOutDt = query.Reservation.CheckOutDateTime;
            res.TotalPrice = query.Reservation.TotalPrice;
            res.RoomPrice = query.RoomPrice;

            res.ListRoomServiceObj = await (from r in context.Reservation
                                            join rs in context.RoomService
                                            on r.ReservationId equals rs.ReservationId
                                            where r.ReservationIdNo == req.name
                                            select new RoomServiceObj
                                            {
                                                ReservationId = r.ReservationId,
                                                RoomServiceId = rs.ServiceId,
                                                ServiceDescr = rs.ServiceDescr,
                                                ServiceDt = rs.ServiceDt,
                                                ServicePrice = rs.ServicePrice,
                                            }).ToListAsync();
            return res;
        }
        public async Task<ResListRoomServiceObj> GetAllReservationByIdNo(ReqByNameObj req)
        {
            ResListRoomServiceObj res = new ResListRoomServiceObj();

            var query = await (
                from r in context.Reservation
                join g in context.Guest on r.GuestId equals g.GuestId
                join rm in context.Room on r.RoomId equals rm.RoomId
                where r.ReservationIdNo == req.name
                select new
                {
                    Reservation = r,
                    GuestName = g.FullName,
                    RoomNumber = rm.RoomNumber,
                    IsVip = g.IsVip,
                    RoomPrice = rm.PricePerNight
                }
            ).AsNoTracking().FirstOrDefaultAsync();

            if (query == null)
                throw new Exception("Reservation not found");

            res.RoomId = query.Reservation.RoomId;
            res.RoomNumber = query.RoomNumber;
            res.GuestName = query.GuestName;
            res.GuestId = query.Reservation.GuestId;
            res.IsVip = query.IsVip;
            res.CheckInDt = query.Reservation.CheckInDateTime;
            res.CheckOutDt = query.Reservation.CheckOutDateTime;
            res.TotalPrice = query.Reservation.TotalPrice;
            res.RoomPrice = query.RoomPrice;

            res.ListRoomServiceObj = await (
                from rs in context.RoomService
                where rs.ReservationId == query.Reservation.ReservationId
                select new RoomServiceObj
                {
                    ReservationId = rs.ReservationId,
                    RoomServiceId = rs.ServiceId,
                    ServiceDescr = rs.ServiceDescr,
                    ServiceDt = rs.ServiceDt,
                    ServicePrice = rs.ServicePrice
                }
            ).ToListAsync();

            res.ReservationIdNo = query.Reservation.ReservationIdNo;

            res.RoomServicePrice = res.ListRoomServiceObj.Sum(x => x.ServicePrice);

            res.TotalPrice = res.RoomPrice + res.RoomServicePrice;

            return res;
        }
    }
}