using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.room;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.roomtype
{
    public class ResListRoomTypeObj : BaseResponseObj
    {
        public List<ResRoomTypeObj> ListRoomTypeObj { get; set; }
    }
}
