using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomByRoomId(ReqByIdObj request);
        Task<Room> GetRoomByRoomNumber(ReqByCodeObj req);
        Task<ResListRoomAndRoomTypeObj> GetRoomAndRoomType();
        Task<ResListRoomAndRoomTypeObj> GetRoomAndRoomTypeById(ReqByIdObj req);
    }
}
