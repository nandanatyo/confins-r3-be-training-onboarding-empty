using AdIns.Template.DTO.Request.RoomType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRoomTypeTrService
    {
        Task AddRoomType(ReqRoomTypeObj request);
        Task AddTestingRoomType(ReqRoomTypeObj request);
    }
}
