using AdIns.Core.Service;
using AdIns.DataModel.Query;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) 
            :base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Reservation> GetReservationByIdNo(ReqByNameObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.ReservationIdNo == req.name)
                .FirstOrDefaultAsync().Result;
            return reservation;
        }
        public async Task<Reservation> GetReservationByGuestId(ReqByIdObj req)
        {
            Reservation reservation = context.Reservation.Where(x => x.GuestId == req.id)
                .FirstOrDefaultAsync().Result;
            return reservation;
        }
        public async Task<ResReservationObj> GetReservationDetailsByReservationId(ReqByIdObj req)
        {
            // Order Header
            ResReservationObj res = await(from r in context.Reservation
                                          join g in context.Guest on r.GuestId equals g.GuestId
                                          join ro in context.Room on r.RoomId equals ro.RoomId
                                          where r.ReservationId == req.id
                                          select new ResReservationObj
                                          {
                                              ReservationId = r.ReservationId,
                                              GuestName = g.FullName,
                                              GuestId = g.GuestId,
                                              RoomId = ro.RoomId,
                                              CheckInDt = r.CheckInDt,
                                              CheckOutDt = (DateTime)r.CheckOutDt
                                          }).FirstOrDefaultAsync();

            res.Services = await (from rs in context.RoomService
                                  join r in context.Reservation on rs.ReservationId equals r.ReservationId
                                  where rs.ReservationId == req.id
                                  select new ResRoomServiceObj
                                  {
                                      ServiceDescr = rs.ServiceDescr,
                                      ServicePrice = rs.ServicePrice,
                                      ServiceDt = rs.ServiceDt
                                  }).ToListAsync();

            return res;
        }
    }
}
