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
        public async Task<RoomType> GetRoomTypeByCode(ReqByCodeObj req)
        {
            RoomType roomType = context.RoomType.Where(x => x.RoomTypeCode == req.code).FirstOrDefaultAsync().Result;
            return roomType;
        }

        public async Task<ResRoomTypeListObj> GetAllRoomTypes()
        {
            ResRoomTypeListObj res = new ResRoomTypeListObj();

            res.ResRoomTypeList = await (from rt in context.RoomType
                                         select new ResRoomTypeObj
                                         {
                                             RoomTypeId = rt.RoomTypeId,
                                             RoomTypeCode = rt.RoomTypeCode,
                                             RoomTypeName = rt.RoomTypeName,
                                             IsActive = rt.IsActive,

                                         }).ToListAsync();
            return res;
        }

        public async Task<Room> GetRoomById(ReqByIdObj req)
        {
            Room room = context.Room.Where(x => x.RoomId == req.id).FirstOrDefaultAsync().Result;
            return room;
        }

        public async Task<Room> GetRoomByNo(ReqByCodeObj req)
        {
            Room room = context.Room.Where(x => x.RoomNumber == req.code).FirstOrDefaultAsync().Result;
            return room;
        }

        public async Task<ResRoomListObj> GetAllRooms()
        {
            ResRoomListObj res = new ResRoomListObj();
            res.ResRoomList = await (from r in context.Room
                                     join rt in context.RoomType
                                     on r.RoomTypeId equals rt.RoomTypeId
                                     orderby r.RoomNumber
                                     select new ResRoomObj
                                     {
                                         RoomId = r.RoomId,
                                         RoomNumber = r.RoomNumber,
                                         RoomStat = r.RoomStat,
                                         PricePerNight = r.PricePerNight,
                                         MaxCapacity = r.MaxCapacity,
                                         RoomTypeId = r.RoomTypeId,
                                         RoomTypeAndNumber = rt.RoomTypeName + " - " + r.RoomNumber,
                                         ConnectedRoomId = r.ConnectedRoomId,
                                     }).ToListAsync();
            return res;
        }

        public async Task<ResRoomTypeObj> GetRoomTypeById(ReqByIdObj req)
        {
            ResRoomTypeObj res = await context.RoomType.Where(x => x.RoomTypeId == req.id).Select(x => new ResRoomTypeObj
            {
                RoomTypeId = x.RoomTypeId,
                RoomTypeCode = x.RoomTypeCode,
                RoomTypeName = x.RoomTypeName,
                IsActive = x.IsActive
            }).FirstOrDefaultAsync();

            return res;
        }
    }
}
