using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor)
            : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<Room> GetById(ReqByIdObj req)
        {
            var room = await context.Rooms.FirstOrDefaultAsync(x => x.RoomId == req.id);
            return room;
        }

        public async Task<bool> Exists(ReqByIdObj roomId)
        {
            return await context.Rooms
                .AnyAsync(x => x.RoomId == roomId.id);
        }

        public async Task Insert(Room room)
        {
            await context.Rooms.AddAsync(room);
            await context.SaveChangesAsync();
        }

        public async Task Update(Room room)
        {
            context.Rooms.Update(room);
            await context.SaveChangesAsync();
        }

        public async Task Remove(Room room)
        {
            context.Rooms.Remove(room);
            await context.SaveChangesAsync();
        }

        public async Task<bool> IsRoomUsedInReservation(ReqByIdObj roomId)
        {
            return await context.Reservations
                .AnyAsync(x => x.RoomId == roomId.id);
        }

        public async Task<int> CountConnectedRooms(ReqByIdObj roomId)
        {
            return await context.Rooms
                .CountAsync(x => x.ConnectedRoomId == roomId.id);
        }

        public async Task<bool> RoomTypeExists(ReqByIdObj roomTypeId)
        {
            return await context.RoomTypes
                .AnyAsync(x => x.RoomTypeId == roomTypeId.id);
        }
    }
}
