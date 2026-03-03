using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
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
    public class RoomTrObService :  BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;
        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<ResRoomObj> GetRoomById(ReqByIdObj req)
        {
            Room room = context.Room.Where(x => x.RoomId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;
            ResRoomObj res = new ResRoomObj();
            res.RoomNumber = room.RoomNumber;
            res.RoomStat = room.RoomStat;
            res.RoomTypeId = room.RoomTypeId;
            res.PricePerNight = room.PricePerNight;
            res.MaxCapacity = room.MaxCapacity;
            res.ConnectedRoomId = room.ConnectedRoomId;

            return res;
        }

        public async Task<ResRoomObj> GetRoomByStat(ReqByStatObj req)
        {
            Room room = context.Room.Where(x => x.RoomStat == req.Stat).AsNoTracking().FirstOrDefaultAsync().Result;
            ResRoomObj res = new ResRoomObj();
            res.RoomNumber = room.RoomNumber;
            res.RoomStat = room.RoomStat;
            res.RoomTypeId = room.RoomTypeId;
            res.PricePerNight = room.PricePerNight;
            res.MaxCapacity = room.MaxCapacity;
            res.ConnectedRoomId = room.ConnectedRoomId;

            return res;
        }
    }
}
