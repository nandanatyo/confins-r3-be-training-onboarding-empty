using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(TemplateContext context)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomById(ReqByIdObj req)
        {
            return await context.Set<Room>()
                .Where(x => x.RoomId == req.id)
                .FirstOrDefaultAsync();
        }

        public async Task<Room> GetRoomByIdLong(long id)
        {
            return await context.Set<Room>()
                .Where(x => x.RoomId == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> CountConnectedRoom(long? connectedRoomId)
        {
            return await context.Set<Room>()
                .Where(x => x.ConnectedRoomId == connectedRoomId)
                .CountAsync();
        }

        public async Task<List<Room>> GetAllRooms()
        {
            return await context.Set<Room>()
                .OrderBy(x => x.RoomNumber)
                .ToListAsync();
        }

        public async Task<ResRoomObj> GetRoomByRoomNumber(string roomNumber)
        {
            var result = await (from r in context.Room
                                join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                                join cr in context.Room on r.ConnectedRoomId equals cr.RoomId into joinedRoom
                                from cr_join in joinedRoom.DefaultIfEmpty()
                                where r.RoomNumber == roomNumber
                                select new ResRoomObj
                                {
                                    RoomId = r.RoomId,
                                    RoomNumber = r.RoomNumber,
                                    RoomStat = r.RoomStat,
                                    RoomTypeId = r.RoomTypeId,
                                    RoomTypeName = rt.RoomTypeName,
                                    PricePerNight = r.PricePerNight,
                                    MaxCapacity = r.MaxCapacity,
                                    ConnectedRoomId = r.ConnectedRoomId,
                                    ConnectedRoomNumber = cr_join != null ? cr_join.RoomNumber : "-"
                                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<List<ResRoomTypeObj>> GetListRoomType()
        {
            return await context.RoomType
            .Select(rt => new ResRoomTypeObj
            {
                RoomTypeId = rt.RoomTypeId,
                RoomTypeName = rt.RoomTypeName
            }).ToListAsync();
        }

        public async Task<List<ResRoomObj>> GetAllRoomsWithTypeName()
        {
            var result = await (from r in context.Room
                                join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                                join cr in context.Room on r.ConnectedRoomId equals cr.RoomId into joinedRoom
                                from cr_join in joinedRoom.DefaultIfEmpty()
                                select new ResRoomObj
                                {
                                    RoomId = r.RoomId,
                                    RoomNumber = r.RoomNumber,
                                    RoomStat = r.RoomStat,
                                    RoomTypeId = r.RoomTypeId,
                                    RoomTypeName = rt.RoomTypeName,
                                    PricePerNight = r.PricePerNight,
                                    MaxCapacity = r.MaxCapacity,
                                    ConnectedRoomId = r.ConnectedRoomId,
                                    ConnectedRoomNumber = cr_join != null ? cr_join.RoomNumber : "-"
                                }).ToListAsync();
            return result;
        }
    }
}
