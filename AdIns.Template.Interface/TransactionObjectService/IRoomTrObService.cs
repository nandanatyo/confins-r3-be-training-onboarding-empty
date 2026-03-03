using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<RoomType> GetRoomTypeByCode(ReqByCodeObj req);
        Task<Room> GetRoomById(ReqByIdObj req);
        Task<Room> GetRoomByNo(ReqByCodeObj req);
    }
}
