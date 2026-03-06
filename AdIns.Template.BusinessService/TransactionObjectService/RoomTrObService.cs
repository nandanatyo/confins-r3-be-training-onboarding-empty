using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor ihttpContextAccessor) : base(ihttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResRoomWithTypeObj> GetRoomById(ReqByIdObj req)
        {
            try
            {
                Room room = await context.Rooms
                    .AsNoTracking()
                    .Include(r => r.Room_RoomType)
                    .Include(r => r.ConnectedRoom)
                    .FirstOrDefaultAsync(r => r.RoomId == req.Id);

                if (room == null)
                     throw new Exception("there is no room") ;

                return new ResRoomWithTypeObj
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    RoomStat = room.RoomStat,
                    PricePerNight = room.PricePerNight,
                    MaxCapacity = room.MaxCapacity,
                    ConnectedRoomId = room.ConnectedRoomId,
                    RoomType = new ResRoomTypeObj
                    {
                        RoomTypeId = room.Room_RoomType.RoomTypeId,
                        RoomTypeCode = room.Room_RoomType.RoomTypeCode,
                        RoomTypeName = room.Room_RoomType.RoomTypeName,
                        IsActive = room.Room_RoomType.IsActive
                    },
                    ConnectedRoom = room.ConnectedRoom != null ? new ResConnectedRoomObj
                    {
                        RoomId = room.ConnectedRoom.RoomId,
                        RoomNumber = room.ConnectedRoom.RoomNumber
                    } : null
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

        public async Task<ResListRoomTypeObj> GetAllRoomTypes()
        {
            try
            {
                List<ResRoomTypeObj> roomTypes = await context.RoomTypes
                    .AsNoTracking()
                    .Select(rt => new ResRoomTypeObj
                    {
                        RoomTypeId = rt.RoomTypeId,
                        RoomTypeCode = rt.RoomTypeCode,
                        RoomTypeName = rt.RoomTypeName,
                        IsActive = rt.IsActive
                    })
                    .ToListAsync();

                return new ResListRoomTypeObj
                {
                    RoomTypeList = roomTypes
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all room types: {ex.Message}", ex);
            }
        }

        public async Task<ResListRoomWithTypeObj> GetAllRoomsWithType()
        {
            try
            {
                List<ResRoomWithTypeObj> rooms = await context.Rooms
                    .AsNoTracking()
                    .Include(r => r.Room_RoomType)
                    .Include(r => r.ConnectedRoom)
                    .Select(r => new ResRoomWithTypeObj
                    {
                        RoomId = r.RoomId,
                        RoomNumber = r.RoomNumber,
                        RoomStat = r.RoomStat,
                        PricePerNight = r.PricePerNight,
                        MaxCapacity = r.MaxCapacity,
                        ConnectedRoomId = r.ConnectedRoomId,
                        RoomType = new ResRoomTypeObj
                        {
                            RoomTypeId = r.Room_RoomType.RoomTypeId,
                            RoomTypeCode = r.Room_RoomType.RoomTypeCode,
                            RoomTypeName = r.Room_RoomType.RoomTypeName,
                            IsActive = r.Room_RoomType.IsActive
                        },
                        ConnectedRoom = r.ConnectedRoom != null ? new ResConnectedRoomObj
                        {
                            RoomId = r.ConnectedRoom.RoomId,
                            RoomNumber = r.ConnectedRoom.RoomNumber
                        } : null
                    })
                    .ToListAsync();

                return new ResListRoomWithTypeObj
                {
                    RoomList = rooms
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all rooms with type: {ex.Message}", ex);
            }
        }
    }
}
