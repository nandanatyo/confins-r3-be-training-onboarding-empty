using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTrService
    {
        Task<Room> AddRoom(ReqAddRoomObj request);
        Task EditRoom(ReqEditRoomObj request);
        Task DeleteRoom(ReqByIdObj request);
    }
}
