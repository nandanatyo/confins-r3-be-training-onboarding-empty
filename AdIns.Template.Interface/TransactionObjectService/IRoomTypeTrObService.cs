using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRoomTypeTrObService
    {
        Task<RoomType> GetRoomTypeById(ReqByIdObj request);
        Task<ResListRoomTypeObj> GetAllActiveRoomTypes();
    }
}
