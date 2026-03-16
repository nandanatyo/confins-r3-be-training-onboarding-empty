using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.RoomService;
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
        public string ReservationNo { get; set; }

        public long GuestId { get; set; }
        public string GuestName { get; set; }

        public long RoomId { get; set; }
        public string RoomNumber { get; set; }

        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }

        public int TotalNights { get; set; }
        public decimal RoomPricePerNight { get; set; }
        public decimal RoomTotal { get; set; }
        public decimal ServiceTotal { get; set; }
        public decimal TotalPrice { get; set; }

        public List<ResRoomServiceObj> Services { get; set; }
    }
}
