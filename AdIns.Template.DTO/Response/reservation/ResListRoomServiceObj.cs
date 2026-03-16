using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.reservation
{
    public class ResListRoomServiceObj : BaseResponseObj
    {
        public List<ResRoomServiceObj> ListRoomServiceObj { get; set; }
    }
}
