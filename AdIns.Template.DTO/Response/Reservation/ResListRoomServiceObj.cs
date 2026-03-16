using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResListRoomServiceObj : BaseRequestObj
    {
        public List<ResRoomServiceObj> roomService { get; set; }
    }
}
