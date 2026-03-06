using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResListRoomWithTypeObj : BaseResponseObj
    {
        public List<ResRoomWithTypeObj> RoomList { get; set; } = new List<ResRoomWithTypeObj>();
    }
}
