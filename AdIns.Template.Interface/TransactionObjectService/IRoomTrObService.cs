using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomByName(ReqByNameObj req);
        Task<Room> GetRoomById(ReqByIdObj req);
        Task<ResRoomObj> GetRoomWithTypeByName(ReqByNameObj req);
        Task<ResRoomListObj> GetAllRooms();
    }
}