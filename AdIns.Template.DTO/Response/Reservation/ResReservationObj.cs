using AdIns.DataModel.Base;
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
        public string ReservationIdNo { get; set; }
        public long GuestId { get; set; }
        public string GuestName { get; set; }
        public long RoomId { get; set; }
        public DateTime CheckInDt { get; set; }
        public DateTime? CheckOutDt { get; set; }
        public decimal TotalPrice { get; set; }
        public List<ReqRoomServiceObj> ListRoomServices { get; set; }
    }
}
