using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Reservation
{
    public class ResDetailReservationObj
    {
        public string ReservationNo { get; set; }

        public long GuestId { get; set; }

        public string FullName { get; set; }

        public long RoomId { get; set; }

        public DateTime CheckInDt { get; set; }

        public DateTime CheckOutDt { get; set; }

        //public List<RoomServiceObj> listRoomServices { get; set; }
    }
}
