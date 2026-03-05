using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Responses.RoomType;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTypeTrObService
    {
        Task<ResRoomTypeListObj> GetAllRoomTypes();
    }
}
