using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddHouseKeepingTaskObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
        public DateTime CheckInDt { get; set; }
        public string RoomNo { get; set; }
    }
}
