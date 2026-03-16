using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        public ReservationTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResReservationObj> GetReservationByReservationNo(ReqByNoObj req)
        {
            // 1. Fetch the main reservation details
            var reservation = await (from rv in context.Reservations
                                     join g in context.Guests on rv.GuestId equals g.GuestId
                                     join ro in context.Rooms on rv.RoomId equals ro.RoomId
                                     where rv.ReservationIdNo == req.No
                                     select new ResReservationObj
                                     {
                                         ReservationId = rv.ReservationId,
                                         ReservationIdNo = rv.ReservationIdNo,
                                         FullName = g.FullName,
                                         IdNo = g.IdNo,
                                         RoomNumber = ro.RoomNumber,
                                         RoomId = rv.RoomId,
                                         CheckInDt = rv.CheckInDt,
                                         CheckOutDt = rv.CheckOutDt
                                     }).FirstOrDefaultAsync();

            // 2. If reservation exists, fetch the associated services
            if (reservation != null)
            {
                reservation.ListRoomServices = await context.RoomServices
                    .Where(rs => rs.ReservationId == reservation.ReservationId)
                    .Select(rs => new ResAllRoomServicesObj
                    {
                        ServiceId = rs.ServiceId,
                        ReservationId = rs.ReservationId,
                        ServiceDesc = rs.ServiceDescr,
                        ServicePrice = rs.ServicePrice,
                        ServiceDt = rs.ServiceDt
                    }).ToListAsync();
            }

            return reservation;
        }
    }
}
