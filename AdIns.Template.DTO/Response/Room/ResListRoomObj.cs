using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResListRoomObj : BaseResponseObj
    {
        public List<ResRoomObj> RoomList { get; set; } = new List<ResRoomObj>();
    }
}
