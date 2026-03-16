using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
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

        public RoomTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }
        public async Task<Room> GetRoomByNo(ReqByNoObj req)
        {
            Room room = await context.Rooms.Where(r => r.RoomNumber == req.No).FirstOrDefaultAsync();

            return room;
        }

        public async Task<ResRoomObj> GetRoomByRoomNumber(ReqByNoObj req)
        {
            ResRoomObj res = await (
                    from r in context.Rooms
                    join rt in context.RoomTypes
                    on r.RoomTypeId equals rt.RoomTypeId
                    where req.No == r.RoomNumber
                    select new ResRoomObj
                    {
                        RoomId = r.RoomId,
                        RoomNumber = r.RoomNumber,
                        RoomTypeId = r.RoomTypeId,
                        RoomTypeName = r.RoomTypes.RoomTypeName,
                        PricePerNight = r.PricePerNight,
                        MaxCapacity = r.MaxCapacity,
                        RoomStat = r.RoomStat
                    }).FirstOrDefaultAsync();

            return res;
        }

        public async Task<ResRoomByRoomIdObj> GetAllRoom()
        {
            ResRoomByRoomIdObj res = new ResRoomByRoomIdObj();

            res.ListRoomByRoomIdObj = ( 
                    from r in context.Rooms
                    join rt in context.RoomTypes
                    on r.RoomTypeId equals rt.RoomTypeId
                    select new ResRoomObj
                    {
                        RoomId = r.RoomId,
                        RoomNumber = r.RoomNumber,
                        RoomTypeId = r.RoomTypeId,
                        RoomTypeName = r.RoomTypes.RoomTypeName,
                        PricePerNight = r.PricePerNight,
                        MaxCapacity = r.MaxCapacity,
                        RoomStat = r.RoomStat,
                        ConnectedRoomId = r.ConnectedRoomId
                    }).ToList();


            return res;

        }

    }
}
