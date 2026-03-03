using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Response.RoomService
{
    public class ResListRoomServiceObj : BaseResponseObj
    {
        public List<ResRoomServiceObj> RoomServiceList { get; set; } = new List<ResRoomServiceObj>();
    }
}
