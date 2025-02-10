using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResListRoomAndRoomTypeObj : BaseResponseObj
    {
        public List<ResRoomAndRoomTypeObj> ListRoomAndRoomTypeObj { get; set; }
    }
}
