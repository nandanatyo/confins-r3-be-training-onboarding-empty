using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.room
{
    public class ResRoomListObj : BaseResponseObj
    {
        // Property ini yang akan di-loop di Angular: response.ListRoomObj
        public List<ResRoomObj> ListRoomObj { get; set; }

        public ResRoomListObj()
        {
            ListRoomObj = new List<ResRoomObj>();
        }
    }
}
