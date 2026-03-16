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
        public string ReservationIdNo { get; set; }
        public string GuestIdNo { get; set; }
        public string FullName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }
    }
}
