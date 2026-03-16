using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Responses.RoomService
{
    public class ResListRoomServiceObj: BaseResponseObj
    {
        public List<ResRoomServiceObj> ListRoomService { get; set; }
    }
}
