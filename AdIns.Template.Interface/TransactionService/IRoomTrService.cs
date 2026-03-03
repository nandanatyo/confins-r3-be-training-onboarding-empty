using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Room;

namespace AdIns.Template.Interface.TransactionService
{
	public interface IRoomTrService
	{
		Task AddRoom(ReqAddRoomObj request);
        Task UpdateStatRoom(ReqUpdateStatRoomObj request);
        Task DeleteRoom(ReqDeleteRoomObj request);
    }
}

