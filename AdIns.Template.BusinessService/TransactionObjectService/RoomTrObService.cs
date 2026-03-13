using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService,  IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService (TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomByRoomNumber (ReqByNumberObj req)
        {
            Room room = await context.Room.Where(x => x.RoomNumber == req.number).FirstOrDefaultAsync();
            return room;
        }

        public async Task<Room> GetRoomByRoomId (ReqByIdObj req)
        {
            Room room = await context.Room.Where(x => x.RoomId == req.id).FirstOrDefaultAsync();
            return room;
        }

        public async Task<ResListRoomObj> GetAllRooms()
        {
            ResListRoomObj res = new ResListRoomObj();

            res.ListRoomObj = (from r in context.Room
                               select new ResRoomObj
                               {
                                   RoomId = r.RoomId,
                                   RoomNumber = r.RoomNumber,
                                   RoomStat = r.RoomStat,
                                   RoomTypeId = r.RoomTypeId,
                                   PricePerNight = r.PricePerNight,
                                   MaxCapacity = r.MaxCapacity,
                                   ConnectedRoomId = r.ConnectedRoomId
                               }).ToList();
            return res;
        }
        public async Task<Room> GetById(long roomId)
        {
            return await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == roomId);
        }

        public async Task<bool> HasOverlappingReservation(
            long roomId,
            DateTime checkIn,
            DateTime checkOut,
            long? excludeReservationId = null)
        {
            return await context.Reservation.AnyAsync(r =>
                r.RoomId == roomId &&
                (excludeReservationId == null || r.ReservationId != excludeReservationId) &&
                r.CheckInDt < checkOut &&
                r.CheckOutDt > checkIn
            );
        }
    }
}
