using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomType;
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
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;
        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<ResRoomObj> GetRoomById(ReqByIdObj req)
        {
            Room room = context.Room.Where(x => x.RoomId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;
            RoomType rt = context.RoomType.Where(r => r.RoomTypeId == room.RoomTypeId).AsNoTracking().FirstOrDefaultAsync().Result;
            ResRoomObj res = new ResRoomObj();
            res.RoomId = room.RoomId;
            res.RoomNumber = room.RoomNumber;
            res.RoomStat = room.RoomStat;
            res.RoomTypeId = room.RoomTypeId;
            res.RoomTypeName = rt.RoomTypeName;
            res.PricePerNight = room.PricePerNight;
            res.MaxCapacity = room.MaxCapacity;
            res.ConnectedRoomId = room.ConnectedRoomId;

            return res;
        }

        public async Task<ResListRoomObj> GetFreeConnectedRoom()
        {
            ResListRoomObj res = new ResListRoomObj();

            res.RoomList = await (from c in context.Room
                                  join r in context.RoomType
                                  on c.RoomTypeId equals r.RoomTypeId
                                  where c.ConnectedRoomId == null
                                  select new ResRoomObj
                                  {
                                      RoomId = c.RoomId,
                                      RoomNumber = c.RoomNumber,
                                      RoomStat = c.RoomStat,
                                      RoomTypeId = c.RoomTypeId,
                                      RoomTypeName = r.RoomTypeName,
                                      PricePerNight = c.PricePerNight,
                                      MaxCapacity = c.MaxCapacity,
                                      ConnectedRoomId = c.ConnectedRoomId,
                                  }).ToListAsync();

            return res;
        }

        public async Task<ResRoomObj> GetRoomByCode(ReqByCodeObj req)
        {
            Room room = context.Room.Where(x => x.RoomNumber == req.Code).AsNoTracking().FirstOrDefaultAsync().Result;
            RoomType rt = context.RoomType.Where(r => r.RoomTypeId == room.RoomTypeId).AsNoTracking().FirstOrDefaultAsync().Result;
            ResRoomObj res = new ResRoomObj();
            res.RoomId = room.RoomId;
            res.RoomNumber = room.RoomNumber;
            res.RoomStat = room.RoomStat;
            res.RoomTypeId = room.RoomTypeId;
            res.RoomTypeName = rt.RoomTypeName;
            res.PricePerNight = room.PricePerNight;
            res.MaxCapacity = room.MaxCapacity;
            res.ConnectedRoomId = room.ConnectedRoomId;

            return res;
        }

        public async Task<List<ResRoomObj>> GetAllRoom()
        {
            return await context.Room
                .Include(x => x.RoomTypes)
                .Include(x => x.ConnectedRoom)
                .Select(r => new ResRoomObj
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    RoomStat = r.RoomStat,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomTypes.RoomTypeName,
                    PricePerNight = r.PricePerNight,
                    MaxCapacity = r.MaxCapacity,
                    ConnectedRoomId = r.ConnectedRoomId,
                    ConnectedRoomNumber = r.ConnectedRoom != null ? r.ConnectedRoom.RoomNumber : null
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ResRoomObj> GetRoomById(long roomId)
        {
            return await context.Room
                .Where(r => r.RoomId == roomId)
                .Select(r => new ResRoomObj
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    RoomStat = r.RoomStat,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomTypes.RoomTypeName,
                    PricePerNight = r.PricePerNight,
                    MaxCapacity = r.MaxCapacity,
                    ConnectedRoomId = r.ConnectedRoomId,
                    ConnectedRoomNumber = r.ConnectedRoom != null ? r.ConnectedRoom.RoomNumber : null
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<Room> GetById(long roomId)
        {
            return await context.Room
                .FirstOrDefaultAsync(x => x.RoomId == roomId);
        }

        public async Task<Room> GetByRoomNumber(string roomNumber)
        {
            return await context.Room
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RoomNumber == roomNumber);
        }

        public async Task<int> CountConnections(long roomId, long? excludeRoomId = null)
        {
            var query = context.Room.AsQueryable();

            if (excludeRoomId != null)
                query = query.Where(x => x.RoomId != excludeRoomId);

            int childCount = await query
                .CountAsync(x => x.ConnectedRoomId == roomId);

            int parentCount = await query
                .Where(x => x.RoomId == roomId && x.ConnectedRoomId != null)
                .CountAsync();

            return childCount + parentCount;
        }

        public async Task<bool> HasActiveReservation(long roomId)
        {
            return await context.Reservation.AnyAsync(x =>
                x.RoomId == roomId &&
                (x.CheckOutDt == null || x.CheckOutDt >= DateTime.Now));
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

        public async Task<List<ResRoomObj>> GetAllAVRoom()
        {
            return await context.Room
                .Include(x => x.RoomTypes)
                .Include(x => x.ConnectedRoom)
                .Where(r => r.RoomStat == "AV")
                .Select(r => new ResRoomObj
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    RoomStat = r.RoomStat,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomTypes.RoomTypeName,
                    PricePerNight = r.PricePerNight,
                    MaxCapacity = r.MaxCapacity,
                    ConnectedRoomId = r.ConnectedRoomId,
                    ConnectedRoomNumber = r.ConnectedRoom != null ? r.ConnectedRoom.RoomNumber : null
                })
                .ToListAsync();
        }
    }
}
