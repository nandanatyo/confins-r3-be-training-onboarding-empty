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
    public class RoomServiceTrObService : BaseService, IRoomServiceTrObService
    {
        private readonly TemplateContext context;

        public RoomServiceTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomServiceObj> GetRoomServicesByReservation(ReqByIdObj req)
        {
            try
            {
                ResListRoomServiceObj result = new ResListRoomServiceObj();

                result.RoomServiceList = await context.RoomServices
                    .AsNoTracking()
                    .Where(rs => rs.ReservationId == req.Id)
                    .Select(rs => new ResRoomServiceObj
                    {
                        ServiceId = rs.ServiceId,
                        ReservationId = rs.ReservationId,
                        ServiceDescr = rs.ServiceDescr,
                        ServicePrice = rs.ServicePrice,
                        ServiceDt = rs.ServiceDt
                    })
                    .ToListAsync();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting room services by reservation: {ex.Message}", ex);
            }
        }

        public async Task<ResReservationObj> GetRoomServicesByReservationNumber(ReqByNoObj req)
        {
            try
            {
                var reservation = await (from r in context.Reservations
                                         join g in context.Guests on r.GuestId equals g.GuestId
                                         where r.ReservationIdNo == req.No
                                         select new ResReservationObj
                                         {
                                             ReservationId = r.ReservationId,
                                             ReservationIdNo = r.ReservationIdNo,
                                             GuestId = r.GuestId,
                                             GuestName = g.FullName, 
                                             RoomId = r.RoomId,
                                             CheckInDt = r.CheckInDt,
                                             CheckOutDt = r.CheckOutDt,
                                             TotalPrice = r.TotalPrice
                                         }).AsNoTracking().FirstOrDefaultAsync();

                if (reservation == null) return null;

                reservation.RoomServices = await context.RoomServices
                    .AsNoTracking()
                    .Where(rs => rs.ReservationId == reservation.ReservationId)
                    .Select(rs => new ResRoomServiceObj
                    {
                        ServiceId = rs.ServiceId,
                        ServiceDescr = rs.ServiceDescr,
                        ServicePrice = rs.ServicePrice,
                        ServiceDt = rs.ServiceDt
                    })
                    .ToListAsync();

                return reservation;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
