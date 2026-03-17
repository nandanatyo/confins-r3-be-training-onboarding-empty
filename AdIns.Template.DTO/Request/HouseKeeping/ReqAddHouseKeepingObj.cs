using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.HouseKeeping
{
    public class ReqAddHouseKeepingObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
        public string CheckInDt { get; set; }
        public string RoomNo { get; set; }
        public bool IsFinished { get; set; }
    }
}
