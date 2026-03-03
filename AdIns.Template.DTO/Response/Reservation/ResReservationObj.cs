using System;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResReservationObj
    {
        public long ReservationId { get; set; }
        public string ReservationIdNo { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime? CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }
        public List<ResRoomServiceObj> RoomServices { get; set; } = new List<ResRoomServiceObj>();
    }

    public class ResRoomServiceObj
    {
        public long ServiceId { get; set; }
        public string ServiceDescr { get; set; }
        public decimal ServicePrice { get; set; }
        public DateTime ServiceDt { get; set; }
    }
}
