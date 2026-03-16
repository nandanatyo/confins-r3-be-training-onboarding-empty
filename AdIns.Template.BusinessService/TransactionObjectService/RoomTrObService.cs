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
        public RoomTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Room> GetRoomByRoomId(ReqByIdObj request)
        {
            Room room = await context.Room
                .Where(x => x.RoomId == request.Id)
                .FirstOrDefaultAsync();

            if(room == null)
            {
                return null;
            }

            return room;
        }

        public async Task<Room> GetRoomByRoomNumber(ReqByNumberObj request)
        {
            Room room = await context.Room
                .Where(x => x.RoomNumber == request.Number)
                .FirstOrDefaultAsync();

            if(room == null)
            {
                return null;
            }

            return room;
        }

        public async Task<ResListRoomObj> GetAllRoom()
        {
            ResListRoomObj res = new ResListRoomObj();
            res.ListRoomObj = (from r in context.Room
                               join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                               select new ResRoomRoomTypeObj
                               {
                                   RoomId = r.RoomId,
                                   RoomNumber = r.RoomNumber,
                                   RoomStat = r.RoomStat,
                                   RoomTypeId = r.RoomTypeId,
                                   RoomTypeName = rt.RoomTypeName,
                                   PricePerNight = r.PricePerNight,
                                   MaxCapacity = r.MaxCapacity,
                                   ConnectedRoomId = r.ConnectedRoomId,
                               }
                               ).ToList();
            return res;
        }

        public async Task<ResRoomRoomTypeObj> GetRoomDisplayByRoomId(ReqByIdObj request)
        {
            Room room = await context.Room
                .Where(x => x.RoomId == request.Id)
                .Include(x => x.RoomTypes)
                .AsNoTracking().FirstOrDefaultAsync();

            if (room == null)
            {
                return null;
            }

            return new ResRoomRoomTypeObj
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomTypes.RoomTypeName,
                PricePerNight= room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId,
            };
        }

        public async Task<ResRoomRoomTypeObj> GetRoomDisplayByRoomNumber(ReqByNumberObj request)
        {
            Room room = await context.Room
                .Where(x => x.RoomNumber == request.Number)
                .Include(x => x.RoomTypes)
                .AsNoTracking().FirstOrDefaultAsync();

            if (room == null)
            {
                return null;
            }

            return new ResRoomRoomTypeObj
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomTypes.RoomTypeName,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId,
            };
        }

        public async Task<ResListRoomObj> GetAllAvailableConnectedRoom()
        {
            ResListRoomObj res = new ResListRoomObj();
            res.ListRoomObj = (from r in context.Room
                               join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                               where context.Room.Count(x => x.ConnectedRoomId == r.RoomId) < 2
                               select new ResRoomRoomTypeObj
                               {
                                   RoomId = r.RoomId,
                                   RoomNumber = r.RoomNumber,
                                   RoomStat = r.RoomStat,
                                   RoomTypeId = r.RoomTypeId,
                                   RoomTypeName = rt.RoomTypeName,
                                   PricePerNight = r.PricePerNight,
                                   MaxCapacity = r.MaxCapacity,
                                   ConnectedRoomId = r.ConnectedRoomId,
                               }
                               ).ToList();
            return res;
        }

        public async Task<ResRoomRoomTypeObj> GetRoomByConnectedRoomId(ReqByIdObj request)
        {
            Room room = await context.Room
                .Where(x => x.ConnectedRoomId == request.Id)
                .Include(x => x.RoomTypes)
                .AsNoTracking().FirstOrDefaultAsync();

            if (room == null)
            {
                return null;
            }

            return new ResRoomRoomTypeObj
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomTypes.RoomTypeName,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId,
            };
        }

        public async Task<ResListRoomObj> GetCurrentConnectedRoom(ReqByIdOptionalObj request)
        {
            ResListRoomObj res = new ResListRoomObj();
            res.ListRoomObj = (from r in context.Room
                               join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                               where context.Room.Count(x => x.ConnectedRoomId == r.RoomId) < 2
                                    ||
                                (request.Id.HasValue && r.RoomId == request.Id)
                               select new ResRoomRoomTypeObj
                               {
                                   RoomId = r.RoomId,
                                   RoomNumber = r.RoomNumber,
                                   RoomStat = r.RoomStat,
                                   RoomTypeId = r.RoomTypeId,
                                   RoomTypeName = rt.RoomTypeName,
                                   PricePerNight = r.PricePerNight,
                                   MaxCapacity = r.MaxCapacity,
                                   ConnectedRoomId = r.ConnectedRoomId,
                               }
                               ).ToList();
            return res;
        }

        public async Task<ResListRoomObj> GetAllAvailableRooms()
        {
            ResListRoomObj res = new ResListRoomObj();
            res.ListRoomObj = (from r in context.Room
                               join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                               where r.RoomStat == "AV"
                               select new ResRoomRoomTypeObj
                               {
                                   RoomId = r.RoomId,
                                   RoomNumber = r.RoomNumber,
                                   RoomStat = r.RoomStat,
                                   RoomTypeId = r.RoomTypeId,
                                   RoomTypeName = rt.RoomTypeName,
                                   PricePerNight = r.PricePerNight,
                                   MaxCapacity = r.MaxCapacity,
                                   ConnectedRoomId = r.ConnectedRoomId,
                               }
                               ).ToList();
            return res;
        }
    }
}
