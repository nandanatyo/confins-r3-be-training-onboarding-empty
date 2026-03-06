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

        public async Task<ResListRoomObj> GetAllRoom()
        {
            ResListRoomObj res = new ResListRoomObj();

            res.RoomList = await (from r in context.Room
                                  join rt in context.RoomType
                                  on r.RoomTypeId equals rt.RoomTypeId
                                  select new ResRoomObj
                                  {
                                      RoomId = r.RoomId,
                                      RoomNumber = r.RoomNumber,
                                      RoomStat = r.RoomStat,
                                      RoomTypeId = r.RoomTypeId,
                                      RoomTypeName = rt.RoomTypeName,
                                      PricePerNight = r.PricePerNight,
                                      MaxCapacity = r.MaxCapacity,
                                      ConnectedRoomId = r.ConnectedRoomId
                                  }).ToListAsync();

            return res;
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
    }
}
