using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
	public class RoomTrObjService: BaseService, IRoomTrObjService
	{
		private readonly TemplateContext context;

		public RoomTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor): base(_iHttpContextAccessor)
		{
            this.context = _context;
        }

		public async Task<Room> GetRoomByRoomNumber(ReqRoomByRoomNumberObj request)
		{
			Room room = context.Room.Where(a => a.RoomNumber == request.RoomNumber).FirstOrDefaultAsync().Result;
			return room;
		}

		public async Task<Room> GetRoomByRoomId(ReqRoomByRoomIdObj request)
		{
            Room room = context.Room.Where(a => a.RoomId == request.RoomId).FirstOrDefaultAsync().Result;
            return room;
        }

		public async Task<ResListRoomObj> GetListRoom()
		{
			ResListRoomObj response = new ResListRoomObj();
			response.ListRoom = (from a in context.Room
								 select new ResRoomObj
								 {
                                     RoomNumber = a.RoomNumber,
									 RoomStat = a.RoomStat,
									 RoomTypeId = a.RoomTypeId,
									 PricePerNight = a.PricePerNight,
									 MaxCapacity = a.MaxCapacity,
									 ConnectedRoomId = a.ConnectedRoomId
                                 }).ToList();
			return response;
        }
	}
}