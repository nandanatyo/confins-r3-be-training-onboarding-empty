using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTypeTrObService
    {
        Task<ResListRoomTypeObj> GetAllRoomType();

        Task<ResRoomTypeObj> GetRoomTypeById(ReqByIdObj req);
    }
}
