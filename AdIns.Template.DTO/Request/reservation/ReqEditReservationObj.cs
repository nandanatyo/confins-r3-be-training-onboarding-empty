using AdIns.Template.DTO.Request.roomService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.reservation
{
    public class ReqEditReservationObj
    {
        public long ReservationId { get; set; }
        public long GuestId { get; set; }
        public long RoomId { get; set; }

        public DateTime CheckInDt { get; set; }
        public DateTime CheckOutDt { get; set; }

        public List<ReqRoomServiceObj> RoomServices { get; set; }
    }
}
