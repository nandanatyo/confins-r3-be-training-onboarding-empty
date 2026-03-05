using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;
        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResRoomListObj> GetAllRooms()
        {
            ResRoomListObj res = new ResRoomListObj();
            res.ListRoom = (from c in context.Room
                            select new ResRoomObj
                            {
                                RoomId = c.RoomId,
                                RoomNumber = c.RoomNumber,
                                RoomStat = c.RoomStat,
                                RoomTypeId = c.RoomTypeId,
                                PricePerNight = c.PricePerNight,
                                MaxCapacity = c.MaxCapacity,
                                ConnectedRoomId = c.ConnectedRoomId,
                            }).ToList();
            return res;
        }

        public async Task<Room> GetRoomById(ReqByIdObj req)
        {
            Room room = await context.Room.Where(x => x.RoomId == req.Id)
                .FirstOrDefaultAsync();
            return room;
        }

        public async Task<Room> GetRoomByNumber(ReqByNumberObj req)
        {
            Room room = await context.Room.Where(x => x.RoomNumber == req.Number)
                .FirstOrDefaultAsync();
            return room;
        }

        public async Task<int> GetTotalConnection(Room room)
        {
            int connection = await context.Room.CountAsync(x => x.ConnectedRoomId == room.RoomId);

            if(room.ConnectedRoomId != null)
            {
                connection++;
            }

            return connection;
        }
    }
}
