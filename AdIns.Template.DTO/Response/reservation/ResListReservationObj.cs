using AdIns.Template.DTO.Response.roomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.reservation
{
    public class ResListReservationObj
    {
        public long ReservationId { get; set; }
        public string ReservationIdNo { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime? CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }

        // Data Tambahan hasil Join (Guest & Room)
        public string GuestName { get; set; }
        public string IdNo { get; set; } // Dari tabel Guest
        public string RoomNo { get; set; } // Dari tabel Room
        public string RoomTypeName { get; set; } // Dari tabel RoomType via Room

        // List Detail (Room Services)
        public List<RoomServiceObj> ListRoomServiceObj { get; set; }

        public ResListReservationObj()
        {
            ListRoomServiceObj = new List<RoomServiceObj>();
        }
    }
}
