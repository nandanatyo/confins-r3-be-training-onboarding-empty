using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.RoomType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RoomType
{
    public class ResRoomTypeListObj : BaseResponseObj
    {
        public List<ResRoomTypeObj> ListRoomTypeObj { get; set; }
    }
}