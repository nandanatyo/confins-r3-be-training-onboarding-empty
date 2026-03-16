using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RoomService
{
    public class ResRoomServiceListObj: BaseResponseObj
    {
        public List<ResRoomServiceObj> RoomService { get; set; }
    }
}
