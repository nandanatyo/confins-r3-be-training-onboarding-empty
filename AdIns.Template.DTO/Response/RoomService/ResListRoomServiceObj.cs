using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RoomService
{
    public class ResListRoomServiceObj : BaseResponseObj
    {
        public List<ResRoomServiceObj> ListRoomServiceObj { get; set; }
    }
}
