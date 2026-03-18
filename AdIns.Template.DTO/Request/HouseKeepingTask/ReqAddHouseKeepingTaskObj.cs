using AdIns.DataModel.Base;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HouseKeepingTask

{

    public class ReqAddHouseKeepingTaskObj : BaseRequestObj

    {

        public string ReservationIdNo { get; set; }

        public string RoomNo { get; set; }

        public bool IsFinished { get; set; }

        public string CheckInDt { get; set; }

    }

}

