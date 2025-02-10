using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqByReservationIdObj : BaseRequestObj
    {
        public long ReservationId { get; set; }
    }
}
