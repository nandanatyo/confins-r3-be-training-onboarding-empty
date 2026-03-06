using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTrService
    {
        Task<ResRoomObj> AddRoom(ReqAddRoomObj request);
        Task<ResRoomObj> EditRoom(ReqEditRoomObj request);
        Task DeleteRoom(ReqByIdObj request);
        Task DeleteRoomByRoomNumber(ReqByNumberObj request);
    }
}
