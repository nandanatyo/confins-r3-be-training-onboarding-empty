using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        Task<ResRoomObj> GetRoomWithTypeByName(ReqByNameObj req);

        Task<Room> GetRoomById(ReqByIdObj req);

        Task<ResRoomListObj> GetAllRooms();
        Room GetRoomByRoomCode(ReqByCodeObj reqByCodeObj);
    }
}
