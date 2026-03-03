using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTrObService
    {
        Task<Room> GetRoomById(ReqByIdObj req);

        Task<Room> GetRoomByIdLong(long id);

        Task<int> CountConnectedRoom(long? connectedRoomId);
    }
}
