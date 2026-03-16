using AdIns.Template.DTO.Response.RoomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResReservationDataObj
    {
        public long ReservationId { get; set; }
        public string ReservationNo { get; set; }
        public string GuestIdNo { get; set; }
        public string GuestName { get; set; }
        public long RoomId { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public List<ResRoomServiceObj> ListRoomService { get; set; }
    }
}
