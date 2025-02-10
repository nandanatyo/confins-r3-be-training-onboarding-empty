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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<Room> GetRoomByRoomId(ReqByIdObj req)
        {
            Room room = context.Room.Where(x => x.RoomId == req.Id).FirstOrDefaultAsync().Result;

            return room;
        }
        public async Task<Room> GetRoomByRoomNumber(ReqByCodeObj req)
        {
            Room room =  context.Room.Where(x => x.RoomNumber == req.Code).FirstOrDefaultAsync().Result;

            return room;
        }

        public async Task<ResListRoomAndRoomTypeObj> GetRoomAndRoomType()
        {
            ResListRoomAndRoomTypeObj res = new ResListRoomAndRoomTypeObj();

            res.ListRoomAndRoomTypeObj = (from r in context.Room
                                              join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                                                select new ResRoomAndRoomTypeObj
                                                {
                                                  RoomId = r.RoomId,
                                                  RoomNumber = r.RoomNumber,
                                                  RoomTypeId = r.RoomTypeId,
                                                  PricePerNight = r.PricePerNight,
                                                  RoomStat = r.RoomStat,
                                                  MaxCapacity = r.MaxCapacity,
                                                  ConnectedRoomId = r.ConnectedRoomId,
                                                  RoomTypeName = rt.RoomTypeName,
                                                  IsActive = rt.IsActive,
                                              }).ToList();

            return res;
        }

        public async Task<ResListRoomAndRoomTypeObj> GetRoomAndRoomTypeById(ReqByIdObj req)
        {
            ResListRoomAndRoomTypeObj res = new ResListRoomAndRoomTypeObj();

            res.ListRoomAndRoomTypeObj = (from r in context.Room
                                          join rt in context.RoomType on r.RoomTypeId equals rt.RoomTypeId
                                          where r.RoomId == req.Id
                                          select new ResRoomAndRoomTypeObj
                                          {
                                              RoomId = r.RoomId,
                                              RoomNumber = r.RoomNumber,
                                              RoomTypeId = r.RoomTypeId,
                                              PricePerNight = r.PricePerNight,
                                              RoomStat = r.RoomStat,
                                              MaxCapacity = r.MaxCapacity,
                                              ConnectedRoomId = r.ConnectedRoomId,
                                              RoomTypeName = rt.RoomTypeName,
                                              IsActive = rt.IsActive,
                                          }).ToList();

            return res;
        }


    }
}
