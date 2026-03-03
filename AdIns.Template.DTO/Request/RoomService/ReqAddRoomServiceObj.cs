using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RoomService
{
    public class ReqAddRoomServiceObj : BaseRequestObj
    {
        public string ServiceDescr { get; set; }
        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }

    }
}
