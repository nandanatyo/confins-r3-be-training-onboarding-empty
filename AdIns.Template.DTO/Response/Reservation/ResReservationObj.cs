using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResReservationObj : BaseResponseObj
    {
        public long ReservationId { get; set; }
        public string ReservationIdNo { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
