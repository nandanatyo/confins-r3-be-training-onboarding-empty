using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqDeleteHouseKeepingReservationObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
    }
}
