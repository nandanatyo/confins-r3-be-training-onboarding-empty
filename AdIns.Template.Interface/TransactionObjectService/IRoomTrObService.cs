using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomById(ReqByIdObj request);
        Task<ResRoomWithTypeIdObj> GetRoomByRoomNumber(ReqByNumberObj request);
        Task<List<Room>> GetRoomListByConnectedId(ReqByIdObj request);
        Task<ResListRoomObj> GetAllAvailableRooms(ReqByNumberObj request);
        Task<ResListRoomObj> GetAllRooms();
        Task<ResRoomDetailObj> GetRoomDetail(ReqByNumberObj request);
    }
}
