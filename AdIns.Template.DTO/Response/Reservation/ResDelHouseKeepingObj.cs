using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResDelHouseKeepingObj : BaseResponseObj
    {
        public DateTime RequestDateTime { get; set; }
        public string ReservationIdNo { get; set; }
    }
}
