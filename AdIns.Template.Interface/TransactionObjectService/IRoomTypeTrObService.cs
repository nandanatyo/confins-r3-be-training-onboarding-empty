using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.RoomType;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTypeTrObService
    {
        Task<ResRoomTypeListObj> GetAllRoomTypes();
        Task<RoomType> GetRoomTypeById(ReqByIdObj req);
    }
}
