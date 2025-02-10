using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Reservation
{
    public class ReqAddReservationObj : BaseRequestObj
    {
        public long ReservationId { get; set; }
        public string ReservationNo { get; set; }
        public string RoomNumber { get; set; }
        public string IdNo { get; set; }

    }
}
