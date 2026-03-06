using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Room
{
    public class ResListRoomPagingObj : BaseResponseObj
    {
        public List<ResRoomPagingObj> Rooms { get; set; } = new();
    }
}
