using System;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;

namespace AdIns.Template.Interface.TransactionObjectService
{
	public interface IRoomTrObjService
	{
		Task<Room> GetRoomByRoomNumber(ReqRoomByRoomNumberObj request);
		Task<Room> GetRoomByRoomId(ReqRoomByRoomIdObj request);
		Task<ResListRoomObj> GetListRoom();
	}
}

