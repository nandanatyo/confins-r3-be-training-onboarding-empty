using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.room;
using AdIns.Template.DTO.Response.roomtype;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTypeTrObService
    {
        Task<ResListRoomTypeObj> GetAllRoomTypes();
        Task<RoomType> GetRoomTypeByRoomTypeId(ReqByIdObj req);
    }
}
