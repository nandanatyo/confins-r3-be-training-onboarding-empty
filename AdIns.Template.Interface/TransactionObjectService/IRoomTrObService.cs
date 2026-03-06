using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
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
        Task<ResRoomObj> GetRoomById(ReqByIdObj req);
        Task<ResRoomObj> GetRoomByStat(ReqByStatObj req);
        Task<ResListRoomObj> GetRoomByRoomType(ReqByIdObj req);
        Task<ResListRoomObj> GetAllRoom();
    }
}
