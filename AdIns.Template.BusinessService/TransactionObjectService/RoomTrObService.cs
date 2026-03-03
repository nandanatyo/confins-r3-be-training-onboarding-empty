using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Room;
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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor ihttpContextAccessor) : base(ihttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResRoomObj> GetRoomById(ReqByIdObj req)
        {
            try
            {
                Room room = await context.Rooms
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.RoomId == req.Id);

                if (room == null)
                    return null;

                return new ResRoomObj
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    RoomStat = room.RoomStat,
                    RoomTypeId = room.RoomTypeId,
                    PricePerNight = room.PricePerNight,
                    MaxCapacity = room.MaxCapacity,
                    ConnectedRoomId = room.ConnectedRoomId
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting room by id: {ex.Message}", ex);
            }
        }

        public async Task<int> CountConnectedRooms(ReqByIdObj req)
        {
            try
            {
                var count = await context.Rooms
                    .AsNoTracking()
                    .Where(r => r.ConnectedRoomId == req.Id || (r.RoomId == req.Id && r.ConnectedRoomId.HasValue))
                    .CountAsync();

                return count;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error counting connected rooms: {ex.Message}", ex);
            }
        }
    }
}
