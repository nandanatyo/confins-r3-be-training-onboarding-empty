using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RoomTrObService : BaseService, IRoomTrObService
    {
        private readonly TemplateContext context;

        public RoomTrObService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public Room GetRoomByRoomCode(ReqByCodeObj req)
        {
            Room room = context.Room
               .Where(x => x.RoomNumber == req.Code)
               .FirstOrDefault();

            return room;
        }

        public async Task<ResRoomObj> GetRoomWithTypeByName(ReqByNameObj req)

        {

            ResRoomObj room = await (from r in context.Room

                                     join rt in context.RoomType

                                     on r.RoomTypeId equals rt.RoomTypeId

                                     where r.RoomNumber == req.name

                                     select new ResRoomObj

                                     {

                                         RoomId = r.RoomId,
                                         RoomNumber = r.RoomNumber,
                                         RoomStat = r.RoomStat,
                                         RoomTypeId = r.RoomTypeId,
                                         PricePerNight = r.PricePerNight,
                                         MaxCapacity = r.MaxCapacity,
                                         ConnectedRoomId = r.ConnectedRoomId,
                                         RoomTypeName = rt.RoomTypeName

                                     }).FirstOrDefaultAsync();

            return room;

        }

        public async Task<Room> GetRoomById(ReqByIdObj req)

        {

            Room room = context.Room.Where(x => x.RoomId == req.id).FirstOrDefaultAsync().Result;

            return room;

        }

        public async Task<ResRoomListObj> GetAllRooms()

        {

            ResRoomListObj res = new ResRoomListObj();

            res.ListRoomObj = (from r in context.Room

                               join rt in context.RoomType

                               on r.RoomTypeId equals rt.RoomTypeId

                               select new ResRoomObj

                               {
                                   RoomId = r.RoomId,
                                   RoomNumber = r.RoomNumber,
                                   RoomStat = r.RoomStat,
                                   RoomTypeId = r.RoomTypeId,
                                   PricePerNight = r.PricePerNight,
                                   MaxCapacity = r.MaxCapacity,
                                   ConnectedRoomId = r.ConnectedRoomId,
                                   RoomTypeName = rt.RoomTypeName

                               }).ToList();

            return res;

        }

    }

}
