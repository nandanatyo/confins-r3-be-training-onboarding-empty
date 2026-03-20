using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqDeleteHouseKeepingObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
    }
}
