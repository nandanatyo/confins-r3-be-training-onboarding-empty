using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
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
        Task<Room> GetRoomByRoomNumber(ReqByNumberObj request);
        Task<List<Room>> GetRoomListById(ReqByIdObj request);
    }
}
