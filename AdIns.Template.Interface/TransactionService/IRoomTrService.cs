using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTrService
    {
        Task AddEditRoom(ReqAddEditRoomObj req);
        Task DeleteRoom(ReqDeleteRoomObj req);
    }
}
