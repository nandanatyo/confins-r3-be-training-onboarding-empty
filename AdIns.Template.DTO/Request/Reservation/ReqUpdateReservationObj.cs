using System;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Reservation
{
	public class ReqUpdateReservationObj
    {
        public long ReservationId { get; set; }

        [StringLength(13)]
        public string ReservationIdNo { get; set; }

        public long GuestId { get; set; }

        public long RoomId { get; set; }

        public DateTime CheckInDt { get; set; }

        public DateTime CheckOutDt { get; set; }

        public decimal TotalPrice { get; set; }
    }
}

