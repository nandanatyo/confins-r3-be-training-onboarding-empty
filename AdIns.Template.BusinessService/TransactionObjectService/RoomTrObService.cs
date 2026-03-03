using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(TemplateContext _context,
            IHttpContextAccessor _iHttpContextAccessor
        ) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<RoomType> GetRoomType(ReqByIdObj req)
        {
            return context.RoomType.Where(a => a.RoomTypeId == req.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
        }

        public async Task<ResListRoomTypeObj> GetAllRoomType()
        {
            ResListRoomTypeObj response = new ResListRoomTypeObj()
            {
                ListRoomType = (from a in context.RoomType
                                select new ResRoomTypeObj
                                {
                                    RoomTypeId = a.RoomTypeId,
                                    RoomTypeCode = a.RoomTypeCode,
                                    RoomTypeName = a.RoomTypeName,
                                    IsActive = a.IsActive
                                }).ToList()
            };

            return response;
        }

        public async Task<Room> GetRoom(ReqByIdObj req)
        {
            return context.Room.Where(a => a.RoomId == req.Id).FirstOrDefaultAsync().Result;
        }

        public async Task<ResListRoomObj> GetConnectedRooms(ReqByIdObj req)
        {
            ResListRoomObj response = new ResListRoomObj()
            {
                ListRoom = (from a in context.Room
                            where a.ConnectedRoomId == req.Id
                            select new ResRoomObj
                            {
                                RoomId = a.RoomTypeId,
                                RoomNumber = a.RoomNumber,
                                RoomStat = a.RoomStat,
                                RoomTypeId = a.RoomTypeId,
                                PricePerNight = a.PricePerNight,
                                MaxCapacity = a.MaxCapacity,
                                ConnectedRoomId = (long)a.ConnectedRoomId
                            }).ToList()
            };

            return response;
        }
    }
}
