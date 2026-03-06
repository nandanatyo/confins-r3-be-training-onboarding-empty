using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.RoomService;
using AdIns.Template.DTO.Response.RoomType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResListRoomTypeObj : BaseResponseObj
    {
        public List<ResRoomTypeObj> RoomTypeList { get; set; }
    }
}
