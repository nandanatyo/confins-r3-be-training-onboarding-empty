using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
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
        Task<ResRoomObj> GetRoomByRoomNumber(ReqByNoObj req);
        Task<Room> GetRoomByNo(ReqByNoObj req);
        Task<ResRoomByRoomIdObj> GetAllRoom();

    }
}
