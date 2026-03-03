using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RoomService
{
    public class ReqListRoomService : BaseRequestObj
    {
        public List<ReqAddRoomService> roomService { get; set; }
    }
}
