using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Response;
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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResListRoomObj> GetAllAvailableRooms(ReqByNumberObj request)
        {
            long? currentConnectedRoomId = await context.Room
                .Where(r => r.RoomNumber == request.Number)
                .Select(r => r.ConnectedRoomId)
                .FirstOrDefaultAsync();
            List<ResRoomObj> resRoomObjs = await (from c in context.Room join rt in context.RoomType
                                                  on c.RoomTypeId equals rt.RoomTypeId
                                                  where (context.Room.Count(r => r.ConnectedRoomId == c.RoomId) < 2 
                                                  || c.RoomId == currentConnectedRoomId) && c.RoomStat == "AV"
                                                  select new ResRoomObj
                                                  {
                                                      RoomId = c.RoomId,
                                                      RoomNumber = c.RoomNumber,
                                                      RoomStat = c.RoomStat,
                                                      RoomType = rt.RoomTypeName,
                                                      MaxCapacity = c.MaxCapacity,
                                                      PricePerNight = c.PricePerNight,
                                                      ConnectedRoomId = c.ConnectedRoomId
                                                  }).AsNoTracking().ToListAsync();
            ResListRoomObj res = new ResListRoomObj();
            res.ListRoom = resRoomObjs;
            return res;
        }

        public async Task<ResListRoomObj> GetAllRooms()
        {
            List<ResRoomObj> resRoomObjs = await (from c in context.Room
                                  join rt in context.RoomType
                                    on c.RoomTypeId equals rt.RoomTypeId
                                    where c.RoomStat.Trim().ToUpper() == "AV"
                                    orderby c.RoomId ascending
                                  select new ResRoomObj
                                  {
                                      RoomId = c.RoomId,
                                      RoomNumber = c.RoomNumber,
                                      RoomStat = c.RoomStat,
                                      RoomType = rt.RoomTypeName,
                                      MaxCapacity = c.MaxCapacity,
                                      PricePerNight = c.PricePerNight,
                                      ConnectedRoomId = c.ConnectedRoomId
                                  }).ToListAsync();
            ResListRoomObj res = new ResListRoomObj();
            res.ListRoom = resRoomObjs;
            return res;
        }

        public async Task<Room> GetRoomById(ReqByIdObj request)
        {
            Room room = await context.Room.Where(x => x.RoomId == request.Id).FirstOrDefaultAsync();
            return room ?? null;
        }

        public async Task<ResRoomWithTypeIdObj> GetRoomByRoomNumber(ReqByNumberObj request)
        {
            ResRoomWithTypeIdObj room = await (from r in context.Room
                                    join rt in context.RoomType
                                    on r.RoomTypeId equals rt.RoomTypeId
                                    where r.RoomNumber == request.Number select new ResRoomWithTypeIdObj
                                    {
                                        RoomId = r.RoomId,
                                        RoomNumber = r.RoomNumber,
                                        RoomStat = r.RoomStat,
                                        RoomTypeId = rt.RoomTypeId,
                                        MaxCapacity = r.MaxCapacity,
                                        PricePerNight = r.PricePerNight,
                                        ConnectedRoomId = r.ConnectedRoomId ?? null
                                    }).AsNoTracking().FirstOrDefaultAsync();
            return room ?? null;
        }

        public async Task<ResRoomDetailObj> GetRoomDetail(ReqByNumberObj request)
        {
            ResRoomDetailObj res = await (from r in context.Room join rt in context.RoomType
                                                              on r.RoomTypeId equals rt.RoomTypeId
                                                              where r.RoomNumber == request.Number
                                                                  select new ResRoomDetailObj
                                                                  {
                                                                      RoomNumber = r.RoomNumber,
                                                                      RoomStat = r.RoomStat,
                                                                      MaxCapacity = r.MaxCapacity,
                                                                      RoomType = rt.RoomTypeName,
                                                                      Price = r.PricePerNight,
                                                                      ConnectedNumbers = (
                                                                        from r2 in context.Room
                                                                        where (r.ConnectedRoomId != null && r2.RoomId == r.ConnectedRoomId)
                                                                              || (r.ConnectedRoomId == null && r2.ConnectedRoomId == r.RoomId)
                                                                        select r2.RoomNumber
                                                                    ).ToList()
                                                                  }
                                                              ).AsNoTracking().FirstOrDefaultAsync();
            return res;
        }

        public async Task<List<Room>> GetRoomListByConnectedId(ReqByIdObj request)
        {
            List<Room> rooms = await context.Room.Where(x => x.ConnectedRoomId == request.Id).AsNoTracking().ToListAsync();
            return rooms ?? new List<Room>();
        }
    }
}
